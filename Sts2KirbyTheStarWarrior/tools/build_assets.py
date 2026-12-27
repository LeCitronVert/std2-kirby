#!/usr/bin/env python3
"""Builds the mod's card portraits, ability icons and HUD images from the kirby_project folder. Safe to re-run.

    python3 tools/build_assets.py ~/Downloads/kirby_project
"""
import argparse
import colorsys
import json
from itertools import groupby
from pathlib import Path

from PIL import Image, ImageColor, ImageDraw

OUT = Path(__file__).resolve().parent.parent / "Sts2KirbyTheStarWarrior" / "images"

# Art file name -> card ID (without the mod prefix)
CARDS = {
    "strike": "strike_kirby", "defend": "defend_kirby", "inhale": "inhale",
} | {name: name for name in (
    "slide_kick", "swallow", "star_bullet", "landia", "wheelie_rider", "final_cutter", "vulcan_jab", "smash_kick",
    "twinkle_star", "hammer_flip", "giant_swing", "ultra_giant_swing", "stone_smash", "air_drop", "smash_shield",
    "super_inhale", "mix", "blaster_bullet", "hypernova_inhale", "hyper_swallow", "hyper_bullet", "dodge", "dive_attack",
    "smooch", "piggyback", "team_attack", "normal_beam", "power_combo",
    "ability_attack", "ability_skill", "ability_power",
)}

# Super Star Ultra "General Rips": large icons (centre of the first one, then the pitch between them)
BIG_ICONS = [
    ["ice", "plasma", "yo_yo", "bomb", "sword", "fire", "wing"],
    ["cutter", "mirror", "beam", "fighter", "parasol", "stone", "wheel"],
    ["jet", "suplex", "hammer", "ninja", "copy"],
]
BIG_CENTER, BIG_PITCH = (760, 53), (65, 80)

# Same sheet, small HUD icons: second row (index in the row)
SMALL_ICONS = {"cook": 1, "crash": 2, "mike": 3, "paint": 6, "sleep": 7}
SMALL_CENTER, SMALL_PITCH = (17, 75), 33

# Wheelie Rider's own sheet: top-left corner of its emblem (32 px)
WHEELIE_ICON = (18, 9)

# "General Rips" again, first small icon: Kirby's face, his character icon
FACE_CENTER = (17, 42)

# Nightmare in Dream Land "Power Icons": top-left corner of the pictures (32 px tall)
NIDL_ICONS = {"needle": (497, 104)}

# No clear emblem for these: a Kirby sprite on a disc of this colour
SPRITE_ICONS = {
    "animal": ("squeak_squad", "Animal", "#8a4b1f"), "cupid": ("squeak_squad", "Cupid", "#d9578f"),
    "ghost": ("squeak_squad", "Ghost", "#4a63b8"), "metal": ("squeak_squad", "Metal", "#5b6470"),
    "ufo": ("nightmare_in_dream_land", "U.F.O.", "#1d3f8f"),
}

QUESTION_MARK = (".###.", "#...#", "....#", "..##.", "..#..", ".....", "..#..")  # Random ability

# Character ability -> (base ability icon, Kirby palette colour, drawn as a ring)
VARIANTS = {
    "demon_sword": ("sword", "#e02020"), "poison_ninja": ("ninja", "#2fae3c"),
    "starry_ufo": ("ufo", "#ff8a1f"), "error_beam": ("beam", "#ffd92e"),
    "bone_suplex": ("suplex", "#9a4fe0"), "foolish_cupid": ("cupid", "#ffd92e"),
    "dragon_fighter": ("fighter", "#9a4fe0"), "silly_paint": ("paint", "#7fd4ff"),
    "blood_ninja": ("ninja", "#ffd92e"), "spire_ufo": ("ufo", "#cfd3d8"),
    "azure_plasma": ("plasma", "#1f9dff"), "cyborg_metal": ("metal", "#cfd3d8"),
    "dragon_sword": ("sword", "#ffd92e"),
}

# Kirby's body, without an ability ("kirby") and with each one: the frames of each animation, as (left, top, right,
# bottom) on a sheet. A frame that lasts longer is repeated. Animations an ability doesn't have are plain Kirby's, in its colour. "skin": that
# colour, when it can't be guessed (see skin()).
BODIES = json.loads((Path(__file__).parent / "kirby_bodies.json").read_text())
LOOPING = ("idle", "full", "rest", "die")
BODY_HEIGHT = 112  # of every frame, feet at the bottom: kirby_character, kirby_merchant and kirby_rest.tscn rely on it

# Nightmare in Dream Land "Backgrounds": the top-left picture. "Intro": Kirby and his bindle, bottom right
SELECT_BACKGROUND = (8, 8, 368, 168)
SELECT_KIRBY = (318, 378, 402, 448)

PINK, DARK_PINK = "#d74894", "#5c1038"  # Sts2KirbyTheStarWarrior.Color, and its outline
SCENES = OUT.parent / "scenes"
RES = "res://Sts2KirbyTheStarWarrior"

NEAREST = Image.Resampling.NEAREST


def find(folder: Path, text: str) -> Image.Image:
    matches = sorted(p for p in folder.iterdir() if p.suffix in (".png", ".gif") and text in p.name)
    if len(matches) != 1:
        raise SystemExit(f"Expected one sheet named '{text}' in {folder}, found {len(matches)}")
    return Image.open(matches[0]).convert("RGBA")


def cover(image: Image.Image, size: tuple[int, int]) -> Image.Image:
    """Fills the size, cropping what sticks out (centred)."""
    scale = max(size[0] / image.width, size[1] / image.height)
    image = image.resize((round(image.width * scale), round(image.height * scale)), Image.Resampling.LANCZOS)
    left, top = (image.width - size[0]) // 2, (image.height - size[1]) // 2
    return image.crop((left, top, left + size[0], top + size[1]))


def disc(diameter: int) -> Image.Image:
    mask = Image.new("L", (64, 64), 0)
    edge = (64 - diameter) // 2
    ImageDraw.Draw(mask).ellipse((edge, edge, 63 - edge, 63 - edge), fill=255)
    return mask


def masked(image: Image.Image, diameter: int = 62) -> Image.Image:
    out = Image.new("RGBA", (64, 64))
    out.paste(image, (0, 0), disc(diameter))
    return out


def ring(icon: Image.Image, color: str, width: int) -> Image.Image:
    out = icon.copy()
    ImageDraw.Draw(out).ellipse((1, 1, 62, 62), outline=color, width=width)
    return out


def first_sprite(sheet: Image.Image) -> Image.Image:
    """The first sprite of a sheet with a flat background: the first blob found from the top-left corner."""
    background = sheet.getpixel((0, 0))
    pixels = sheet.load()
    solid = {(x, y) for y in range(60) for x in range(60) if pixels[x, y] != background and pixels[x, y][3]}
    todo = [min(solid, key=lambda p: p[0] + p[1])]
    blob = set(todo)
    while todo:
        x, y = todo.pop()
        for near in ((x + dx, y + dy) for dx in (-1, 0, 1) for dy in (-1, 0, 1)):
            if near in solid and near not in blob:
                blob.add(near)
                todo.append(near)
    left, top = min(x for x, _ in blob), min(y for _, y in blob)
    out = Image.new("RGBA", (max(x for x, _ in blob) - left + 1, max(y for _, y in blob) - top + 1))
    for x, y in blob:
        out.putpixel((x - left, y - top), pixels[x, y])
    return out


def ability_icons(sprites: Path) -> dict[str, Image.Image]:
    icons = {}
    ssu = find(sprites / "super_star_ultra", "General Rips")
    for row, names in enumerate(BIG_ICONS):
        for column, name in enumerate(names):
            x, y = BIG_CENTER[0] + BIG_PITCH[0] * column, BIG_CENTER[1] + BIG_PITCH[1] * row
            icons[name] = masked(ssu.crop((x - 32, y - 32, x + 32, y + 32)), 64)
    for name, column in SMALL_ICONS.items():
        x, y = SMALL_CENTER[0] + SMALL_PITCH * column, SMALL_CENTER[1]
        icons[name] = masked(ssu.crop((x - 16, y - 16, x + 16, y + 16)).resize((64, 64), NEAREST), 64)
    nidl = find(sprites / "nightmare_in_dream_land", "Power Icons")
    for name, (x, y) in NIDL_ICONS.items():
        icons[name] = ring(masked(nidl.crop((x, y, x + 32, y + 32)).resize((64, 64), NEAREST)), "#ffffff", 3)
    x, y = WHEELIE_ICON
    wheelie = find(sprites / "super_star_ultra", "Wheelie Rider").crop((x, y, x + 32, y + 32))
    icons["wheelie_rider"] = masked(wheelie.resize((64, 64), NEAREST), 64)
    for name, (folder, sheet, color) in SPRITE_ICONS.items():
        sprite = first_sprite(find(sprites / folder, f"- {sheet} Kirby"))
        sprite = sprite.resize((sprite.width * 2, sprite.height * 2), NEAREST)
        icon = Image.new("RGBA", (64, 64), color)
        icon.alpha_composite(sprite, (max(0, (64 - sprite.width) // 2), max(0, (64 - sprite.height) // 2)))
        icons[name] = ring(masked(icon), "#ffffff", 3)
    for name, (base, color) in VARIANTS.items():
        icons[name] = ring(icons[base], color, 6)
    none = ring(masked(Image.new("RGBA", (64, 64), "#3a3a3a")), "#b0b0b0", 5)
    ImageDraw.Draw(none).line((14, 50, 50, 14), fill="#b0b0b0", width=6)
    icons["none"] = none
    unknown = ring(masked(Image.new("RGBA", (64, 64), DARK_PINK)), "#ffffff", 3)
    for y, row in enumerate(QUESTION_MARK):
        for x, pixel in enumerate(row):
            if pixel == "#":
                ImageDraw.Draw(unknown).rectangle((17 + x * 6, 11 + y * 6, 22 + x * 6, 16 + y * 6), fill="#ffd92e")
    icons["random"] = unknown
    return icons


def ability_card(icon: Image.Image) -> Image.Image:
    """The picture of the card that offers the ability: its icon on pink."""
    image = Image.new("RGBA", (500, 380), DARK_PINK)
    ImageDraw.Draw(image).ellipse((-60, -120, 559, 499), fill=PINK)
    image.alpha_composite(icon.resize((256, 256), NEAREST), (122, 62))
    return image


def character_icon(sprites: Path) -> tuple[Image.Image, Image.Image]:
    """Kirby's face, and the white silhouette the game draws behind it as an outline."""
    x, y = FACE_CENTER
    face = find(sprites / "super_star_ultra", "General Rips").crop((x - 16, y - 16, x + 16, y + 16))
    size = (116, 116)
    icon, outline = Image.new("RGBA", (128, 128)), Image.new("RGBA", (128, 128))
    icon.paste(masked(face.resize((64, 64), NEAREST), 64).resize(size, Image.Resampling.LANCZOS), (6, 6))
    ImageDraw.Draw(outline).ellipse((1, 1, 126, 126), fill="#ffffff")
    return icon, outline


def body_frame(sheet: Image.Image, rect: list[int], background: str | None) -> Image.Image:
    sprite = sheet.crop(rect)
    if background is None:
        return sprite
    color, pixels = ImageColor.getrgb(background), sprite.load()
    for x in range(sprite.width):
        for y in range(sprite.height):
            if pixels[x, y][:3] == color:
                pixels[x, y] = (0, 0, 0, 0)
    return sprite


def skin(idle: Image.Image) -> tuple[int, int, int]:
    """Kirby's main colour: the most common one in the lower half of his idle sprite, the outline aside."""
    colors = idle.crop((0, idle.height // 2, idle.width, idle.height)).getcolors()
    return max((count, color[:3]) for count, color in colors if color[3] and max(color[:3]) > 60)[1]


def same_hue(first: tuple[int, int, int], second: tuple[int, int, int]) -> bool:
    hues = [colorsys.rgb_to_hsv(*(c / 255 for c in color))[0] for color in (first, second)]
    return min(abs(hues[0] - hues[1]), 1 - abs(hues[0] - hues[1])) < 0.05


def body_center(sprite: Image.Image, color: tuple[int, int, int]) -> int:
    """Where Kirby is in a frame, whatever he holds or swings: the middle of what has his colour."""
    pixels = sprite.load()
    columns = sorted(x for x in range(sprite.width) for y in range(sprite.height) if pixels[x, y][:3] == color)
    return columns[len(columns) // 2] if len(columns) > 40 else sprite.width // 2


def recolor(image: Image.Image, main_color: tuple[int, int, int], target: str) -> Image.Image:
    """Palette swap: the shades of Kirby's main colour become shades of the target."""
    hue, saturation, value = colorsys.rgb_to_hsv(*(c / 255 for c in main_color))
    new_hue, new_saturation, new_value = colorsys.rgb_to_hsv(*(c / 255 for c in ImageColor.getrgb(target)))
    swaps = {}
    for _, color in image.getcolors(image.width * image.height):
        h, s, v = colorsys.rgb_to_hsv(*(c / 255 for c in color[:3]))
        distance = min(abs(h - hue), 1 - abs(h - hue))
        if not color[3] or v < 0.2 or (s < 0.1) != (saturation < 0.1) or (saturation >= 0.1 and distance > 0.09):
            continue
        shade = colorsys.hsv_to_rgb(new_hue, min(1, new_saturation * (s / saturation if saturation else 1)),
                                    min(1, new_value * v / value))
        swaps[color] = (*(round(c * 255) for c in shade), color[3])
    out, pixels = image.copy(), image.load()
    for x in range(image.width):
        for y in range(image.height):
            if pixels[x, y] in swaps:
                out.putpixel((x, y), swaps[pixels[x, y]])
    return out


def body(sprites: Path, name: str) -> tuple[Image.Image, str, tuple[int, int, int]]:
    """A body's sheet (an animation per row), the SpriteFrames resource that cuts it (file name left out), his colour."""
    colors = {}
    for owner in ("kirby", name):
        source = BODIES[owner]
        sheet = Image.open(sprites / source["sheet"]).convert("RGBA")
        idle = body_frame(sheet, source["animations"]["idle"][0], source["background"])
        colors[owner] = ImageColor.getrgb(source["skin"]) if "skin" in source else skin(idle)

    rows = []
    for animation in BODIES["kirby"]["animations"]:
        owner = name if animation in BODIES[name]["animations"] else "kirby"
        source, color = BODIES[owner], colors[owner]
        sheet = Image.open(sprites / source["sheet"]).convert("RGBA")
        frames = []
        for rect, same in groupby(source["animations"][animation]):
            sprite = body_frame(sheet, rect, source["background"])
            center = body_center(sprite, color)
            if owner != name and not same_hue(color, colors[name]):
                sprite = recolor(sprite, color, "#%02x%02x%02x" % colors[name])
            frames.append((sprite, center, len(list(same))))
        rows.append((animation, frames))

    every_frame = [f for _, frames in rows for f in frames]
    half = max(max(center, sprite.width - center) for sprite, center, _ in every_frame)
    if (tallest := max(sprite.height for sprite, _, _ in every_frame)) > BODY_HEIGHT:
        raise SystemExit(f"{name}: a frame is {tallest} px tall, BODY_HEIGHT is {BODY_HEIGHT}")
    out = Image.new("RGBA", (half * 2 * max(len(f) for _, f in rows), BODY_HEIGHT * len(rows)))
    textures, entries = [], []
    for row, (animation, frames) in enumerate(rows):
        cells = []
        for column, (sprite, center, duration) in enumerate(frames):
            out.paste(sprite, (half * (2 * column + 1) - center, BODY_HEIGHT * (row + 1) - sprite.height))
            textures.append(f'[sub_resource type="AtlasTexture" id="{animation}{column}"]\natlas = ExtResource("1")\n'
                            f"region = Rect2({half * 2 * column}, {BODY_HEIGHT * row}, {half * 2}, {BODY_HEIGHT})\n")
            cells.append(f'{{\n"duration": {duration}.0,\n"texture": SubResource("{animation}{column}")\n}}')
        entries.append(f'{{\n"frames": [{", ".join(cells)}],\n"loop": {str(animation in LOOPING).lower()},\n'
                       f'"name": &"{animation}",\n"speed": 12.0\n}}')
    resource = (f'[gd_resource type="SpriteFrames" load_steps={len(textures) + 2} format=3]\n\n'
                f'[ext_resource type="Texture2D" path="{RES}/images/sprites/%s.png" id="1"]\n\n'
                + "\n".join(textures) + f"\n[resource]\nanimations = [{', '.join(entries)}]\n")
    return out, resource, colors[name]


def save_bodies(sprites: Path) -> int:
    folder = SCENES / "bodies"
    folder.mkdir(parents=True, exist_ok=True)
    for name in BODIES:
        sheet, frames, main_color = body(sprites, name)
        looks = {name: sheet} | {variant: recolor(sheet, main_color, color)
                                 for variant, (base, color) in VARIANTS.items() if base == name}
        for look, image in looks.items():
            save(image, "sprites", f"{look}.png")
            (folder / f"{look}.tres").write_text(frames % look)
    return len(BODIES) + len(VARIANTS)


def select_kirby(sprites: Path) -> Image.Image:
    """Kirby alone, out of the intro's drawing: what his solid black outline encloses (the mountain's is grey)."""
    image = find(sprites / "nightmare_in_dream_land", "Intro").crop(SELECT_KIRBY)
    pixels = image.load()
    outline = {(x, y) for y in range(image.height) for x in range(image.width) if pixels[x, y][:3] == (0, 0, 0)}
    border = [(x, y) for y in range(image.height) for x in range(image.width)
              if x in (0, image.width - 1) or y in (0, image.height - 1)]
    todo = [p for p in border if p not in outline]
    outside = set(todo)
    while todo:
        x, y = todo.pop()
        for near in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
            if (0 <= near[0] < image.width and 0 <= near[1] < image.height
                    and near not in outline and near not in outside):
                outside.add(near)
                todo.append(near)
    for p in outside:
        pixels[p] = (0, 0, 0, 0)
    return image.crop(image.getbbox())


def orb(size: int) -> Image.Image:
    """Energy orb, drawn 8 times bigger then shrunk to smooth it."""
    big = 512
    image = Image.new("RGBA", (big, big))
    draw = ImageDraw.Draw(image)
    draw.ellipse((8, 8, 503, 503), fill=DARK_PINK)
    draw.ellipse((36, 36, 475, 475), fill=PINK)
    draw.chord((36, 36, 475, 475), 20, 160, fill="#c03a80")
    draw.ellipse((270, 86, 400, 176), fill="#f7b4d6")
    return image.resize((size, size), Image.Resampling.LANCZOS)


def portrait(background: Image.Image, kirby: Image.Image, locked: bool) -> Image.Image:
    """Character select button."""
    image = cover(background.resize((background.width * 2, background.height * 2), NEAREST), (132, 195))
    scale = 1.9
    big = kirby.resize((round(kirby.width * scale), round(kirby.height * scale)), NEAREST)
    image.alpha_composite(big.crop((0, 0, min(big.width, 126), big.height)), (6, 184 - big.height))
    if locked:
        image = Image.blend(image.convert("L").convert("RGBA"), Image.new("RGBA", image.size, "#101014"), 0.6)
    ImageDraw.Draw(image).rectangle((0, 0, 131, 194), outline="#101014" if locked else DARK_PINK, width=3)
    return image


def save(image: Image.Image, *path: str) -> None:
    target = OUT.joinpath(*path)
    target.parent.mkdir(parents=True, exist_ok=True)
    image.save(target)


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("project", type=Path, help="the kirby_project folder (cards/, hud/, sprites/)")
    project = parser.parse_args().project.expanduser()

    for art, card in CARDS.items():
        image = Image.open(project / "cards" / f"{art}.png").convert("RGBA")
        save(cover(image, (1000, 760)), "card_portraits", "big", f"{card}.png")
        save(cover(image, (250, 190)), "card_portraits", f"{card}.png")
    icons = ability_icons(project / "sprites")
    for name, icon in icons.items():
        save(icon, "abilities", f"{name}.png")
        save(icon.resize((256, 256), NEAREST), "abilities", "big", f"{name}.png")
        save(ability_card(icon), "abilities", "cards", f"{name}.png")
    icon, outline = character_icon(project / "sprites")
    save(icon, "charui", "character_icon_kirby.png")
    save(outline, "charui", "character_icon_kirby_outline.png")
    for size, name in ((24, "text_energy_kirby"), (74, "big_energy_kirby"), (128, "energy_counter_kirby")):
        save(orb(size), "charui", f"{name}.png")

    bodies = save_bodies(project / "sprites")

    background = find(project / "sprites" / "nightmare_in_dream_land", "Backgrounds.png").crop(SELECT_BACKGROUND)
    kirby = select_kirby(project / "sprites")
    save(background, "charselect", "background.png")
    save(kirby, "charselect", "kirby.png")
    save(portrait(background, kirby, locked=False), "charui", "char_select_kirby.png")
    save(portrait(background, kirby, locked=True), "charui", "char_select_kirby_locked.png")
    save(Image.open(project / "hud" / "ouch.png").convert("RGBA"), "ui", "ouch.png")
    print(f"{len(CARDS)} cards, {len(icons)} ability icons, {bodies} bodies and UI images written to {OUT}")


if __name__ == "__main__":
    main()
