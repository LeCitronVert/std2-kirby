#!/usr/bin/env python3
"""Builds the mod's card portraits, ability icons and HUD images from the kirby_project folder. Safe to re-run.

    python3 tools/build_assets.py ~/Downloads/kirby_project
"""
import argparse
import colorsys
import json
import math
from itertools import groupby
from pathlib import Path

from PIL import Image, ImageColor, ImageDraw, ImageFilter

OUT = Path(__file__).resolve().parent.parent / "Sts2KirbyTheStarWarrior" / "images"

# Parts of the arts to use, when the middle isn't the right one
CARD_CROPS = {
    "hyper_needle": (24, 283, 357, 536), "cutter_strike": (172, 0, 624, 344), "hyper_boomerang": (0, 55, 268, 259),
    "mince_meat": (645, 0, 1380, 558), "smash_punch": (130, 0, 727, 454), "force_blast": (120, 0, 717, 454),
    "giga_force_blast": (185, 0, 974, 600), "mega_force_blast": (330, 0, 893, 428),
    "stone_sculpture": (0, 2, 336, 257),
    "cycle_beam": (130, 0, 977, 644), "flare_beam": (0, 90, 734, 648), "beam_blast": (0, 0, 1326, 1008),
    "wave_beam": (290, 0, 1056, 582), "beam_whip": (0, 122, 276, 332),
    "stocks_up": (0, 95, 538, 504), "chain_bomb": (0, 40, 890, 716), "longer_fuse": (141, 0, 1036, 680),
    "cook": (274, 0, 1256, 746), "cook_and_a-takeout": (0, 60, 624, 534),
}

# Art file name -> card ID (without the mod prefix)
CARDS = {
    "strike": "strike_kirby", "defend": "defend_kirby", "inhale": "inhale",
    "bEaM_AtTaCk_0": "beam_attack", "bEaM_AtTaCk_1": "beam_attack_1", "bEaM_AtTaCk_2": "beam_attack_2",
    "hover": "float", "sommersault_kick": "somersault_kick", "stocks_up": "stock_up",
    "cook_and_a-takeout": "cook_and_takeout",
} | {name: name for name in (
    "slide_kick", "swallow", "star_bullet", "landia", "wheelie_rider", "final_cutter", "vulcan_jab", "smash_kick",
    "twinkle_star", "hammer_flip", "giant_swing", "ultra_giant_swing", "stone_smash", "air_drop", "smash_shield",
    "super_inhale", "mix", "blaster_bullet", "hypernova_inhale", "hyper_swallow", "hyper_bullet", "dodge", "dive_attack",
    "smooch", "piggyback", "team_attack", "normal_beam", "power_combo", "ouchie_ouch", "tough_guard",
    "ability_attack", "ability_skill", "ability_power",
    "call_friend", "mint_leaf", "air_bullet", "mega_air_bullet", "friend_of_darkness", "back_at_ya", "fury_bullet",
    "balloon_bullet", "a_little_nap", "super_abilities", "star_rod", "spit_take", "star_spit", "tackle", "guard",
    "ability_star", "star_barrage", "payback", "recoil", "mouthful", "bubble_stash", "energy_drink",
    "easy_come_easy_go", "big_lungs", "big_exhale", "hey_buddy", "copy_buddy", "buddy_bullet", "return_to_sender",
    "paint_charge", "paint_blast",
    "needle_charge", "needle_defend", "hyper_needle", "needle_burst", "rolling_needle", "needle_guard",
    "counting_needles", "falling_spine", "wall_stick",
    "cutter_strike", "cutter_boomerang", "hyper_boomerang", "cutter_dash", "revv_up", "sweep_cutter", "sharp_cutter",
    "mince_meat", "cleaving_cutter",
    "smash_punch", "foe_grab", "force_blast", "giga_force_blast", "mega_force_blast", "fighters_grit", "rising_break",
    "judo_throw", "star_power",
    "animal_strike", "dig", "drill_attack", "hyper_drill", "scratch", "animal_strength",
    "stone_defend", "stone_uppercut", "mighty_uppercut", "stone_sculpture", "hard_as_stone", "turbo_stone",
    "beam_strike", "capture_beam", "beam_charge", "ultra_charge", "beam_revolution", "cycle_beam", "flare_beam",
    "beam_blast", "wave_beam", "beam_whip",
    "bomb_throw", "bonus_bombs", "bomb_bowl", "bombs_away", "longer_fuse", "chain_bomb", "beautiful_fireworks",
    "cook",
)}

# Super Star Ultra "General Rips": large icons (centre of the first one, then the pitch between them)
BIG_ICONS = [
    ["ice", "plasma", "yo_yo", "bomb", "sword", "fire", "wing"],
    ["cutter", "mirror", "beam", "fighter", "parasol", "stone", "wheel"],
    ["jet", "suplex", "hammer", "ninja", "copy"],
]
BIG_CENTER, BIG_PITCH = (760, 53), (65, 80)

# Same sheet, small HUD icons: second row (index in the row). Mix isn't an ability: it's for its potion
SMALL_ICONS = {"mix": 0, "cook": 1, "crash": 2, "mike": 3, "paint": 6, "sleep": 7}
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

# Character ability -> (base ability icon, colour of the ring around it, and of Kirby without a VARIANT_PALETTES)
VARIANTS = {
    "demon_sword": ("sword", "#e02020"), "poison_ninja": ("ninja", "#2fae3c"),
    "starry_ufo": ("ufo", "#ff8a1f"), "error_beam": ("beam", "#ffd92e"),
    "bone_suplex": ("suplex", "#9a4fe0"), "foolish_cupid": ("cupid", "#ffd92e"),
    "dragon_fighter": ("fighter", "#9a4fe0"), "silly_paint": ("paint", "#7fd4ff"),
    "blood_ninja": ("ninja", "#ffd92e"), "spire_ufo": ("ufo", "#cfd3d8"),
    "azure_plasma": ("plasma", "#1f9dff"), "cyborg_metal": ("metal", "#cfd3d8"),
    "dragon_sword": ("sword", "#ffd92e"),
}

# Super Star Ultra "Kirby": the palettes at the bottom, by position in the grid. Each has the same slots: six shades of
# his body, his outline, then three shades of his feet.
PALETTES = {
    "normal": (0, 0), "player_2": (2, 0), "fire": (4, 0), "beam": (0, 1), "ice": (2, 1), "suplex": (4, 1),
    "plasma": (2, 2), "ninja": (4, 2),
}
PALETTE_CORNER, PALETTE_PITCH = (51, (4508, 4544, 4579, 4615)), 75
PALETTE_TOLERANCE = 12  # per channel: the sheets' rips round the colours differently
HAT_SHADOW, HAT_SHADOW_SLOT = (232, 88, 136), 4  # the shade under some hats: in no palette, so it follows this body shade

# The palette a base ability's own sheet is drawn with, when it isn't the normal one
SHEET_PALETTES = {"beam": "beam", "fire": "fire", "ninja": "ninja", "plasma": "plasma", "suplex": "suplex"}

# Character ability -> its palette. The others have no close one: they get shades of their colour in VARIANTS.
VARIANT_PALETTES = {
    "demon_sword": "fire", "poison_ninja": "plasma", "error_beam": "player_2", "bone_suplex": "ninja",
    "foolish_cupid": "beam", "dragon_fighter": "ninja", "silly_paint": "ice", "blood_ninja": "beam",
    "azure_plasma": "ice", "dragon_sword": "beam",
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

# The start-of-run transition (Visuals/VacuumTransition.cs): rectangles on plain Kirby's sheet. In the first one, he faces us with
# an arm up. That arm is redrawn at each of these angles (0 is to the right, 90 is up) to make him wave
WAVE = (339, 58, 363, 82)
WAVE_ANGLES = (80, 55, 30)
WAVE_SHOULDER, WAVE_ARM_LENGTH, WAVE_ARM_RADIUS = (17.5, 9), 7.5, 3.2
WAVE_ARM_ROWS = 10  # Where the drawn arm is removed, from the top
WAVE_MOUTH = (10, 11, 15, 16)
RUN = [(161, 231, 191, 255), (196, 231, 219, 255), (224, 231, 245, 255), (250, 231, 272, 255),
       (277, 231, 300, 255), (305, 231, 327, 255), (332, 231, 353, 255), (358, 231, 381, 255)]
LINES_FRAME = (34, 26)  # Every frame, feet at the bottom center. VacuumTransition.cs relies on it
LINES, CHEEKS = "#ffe1f0", "#ff5fae"

# Paint's own sheet: a drop and a splat of each colour (Visuals/PaintSplats.cs relies on the layout: a column per colour)
PAINT_DROPS = [(x, 732, x + 14, 746) for x in (4, 54, 104, 154, 204)]
PAINT_SPLATS = [(21, 723, 51, 755), (75, 727, 97, 751), (121, 723, 151, 755), (175, 727, 197, 751), (225, 727, 247, 751)]
PAINT_CELL = 32

# Cutter's own sheet: the thrown blade's spin, yellow and orange in turn (Visuals/CutterBlade.cs relies on the layout: a row)
CUTTER_BLADES = [(823, 9, 854, 32), (860, 36, 891, 58), (895, 10, 926, 32), (933, 35, 964, 57),
                 (825, 36, 856, 58), (860, 9, 891, 32), (895, 36, 926, 58), (931, 11, 962, 33)]
CUTTER_CELL = 32

# Fighter's own sheet: the fire shot, then the rising flames, each going out (Visuals/FighterFire.cs relies on the layout)
FIGHTER_FIRE = [[(835, 51, 890, 83), (898, 52, 928, 82), (941, 53, 957, 81)],
                [(825, 297, 852, 351), (863, 297, 888, 344), (901, 297, 921, 312)]]
FIGHTER_CELL = 56

# Animal's own sheet: four claw marks of two frames, then a big swipe (Visuals/AnimalClaws.cs relies on the layout)
ANIMAL_CLAWS = [[(14, 470, 47, 506), (54, 470, 89, 506), (102, 470, 136, 506), (142, 470, 177, 506),
                 (381, 470, 412, 506), (422, 470, 450, 506), (467, 470, 495, 506), (507, 470, 537, 506)],
                [(123, 437, 161, 458), (165, 434, 197, 462), (203, 428, 235, 464), (242, 439, 274, 454)]]
ANIMAL_CELL = 40

# Stone's own sheet: Kirby as a rock (Hard as Stone's icon), and the stone and golden fists (Visuals/StoneFist.cs)
STONE_ROCK = (253, 1727, 278, 1747)
STONE_FISTS = [(176, 1880, 198, 1909), (335, 1880, 357, 1909)]
STONE_CELL = 32

# Beam's own sheet: the orb's sizes, above the shot and the lightning (Visuals/BeamEffects.cs relies on the layout)
BEAM_ORBS = [(343, 717, 359, 733), (360, 716, 378, 734), (379, 715, 399, 735), (400, 714, 422, 736)]
BEAM_SHOT = (426, 713, 454, 738)
BEAM_LIGHTNING = [(357, 744, 373, 757), (375, 742, 391, 757), (393, 742, 409, 754)]
BEAM_CELL = 32
# Its powers' icons
BEAM_ICONS = {
    "beam_charge_power": BEAM_ORBS[0], "ultra_charge_power": BEAM_ORBS[3], "wave_beam_power": BEAM_SHOT,
    "capture_beam_power": BEAM_LIGHTNING[1], "flare_beam_power": (320, 717, 340, 734), "beam_whip_power": (360, 766, 378, 784),
}

# Bomb's own sheet: the bomb with its fuse burning, above the explosion (Visuals/BombEffects.cs relies on the layout)
BOMB_FUSES = [(5, 399, 27, 425), (30, 395, 56, 425), (61, 392, 89, 425), (94, 390, 122, 425)]
BOMB_EXPLOSION = [(45, 442, 55, 452), (62, 440, 76, 454), (84, 438, 100, 454), (107, 438, 123, 454)]
BOMB_CELL = 40
BOMB_RIGHT, BOMB_BOTTOM = 29, 38  # Of the bomb in its cell: the fuses don't all have the same size
# Its powers' icons
BOMB_ICONS = {
    "bomb_power": BOMB_FUSES[1], "longer_fuse_power": (9, 435, 27, 458), "beautiful_fireworks_power": BOMB_EXPLOSION[2],
}

# Cook's sheet: the pot on the fire (Visuals/CookingPot.cs relies on the layout), and off it for the Leftovers potion
COOK_POTS = [(312, 111, 360, 149), (364, 111, 412, 149), (416, 111, 464, 149), (468, 111, 516, 149)]
COOK_LEFTOVERS = (180, 160, 228, 189)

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


def palette(sprites: Path, name: str) -> list[tuple[int, int, int]]:
    column, row = PALETTES[name]
    sheet = find(sprites / "super_star_ultra", "Abilities - Kirby.png")
    x, y = PALETTE_CORNER[0] + PALETTE_PITCH * column + 4, PALETTE_CORNER[1][row] + 4
    slots = [(x + 8 * i, y) for i in range(2, 8)] + [(x + 8 * i, y + 8) for i in range(4)]
    return [sheet.getpixel(slot)[:3] for slot in slots]


def swap_palette(image: Image.Image, source: list[tuple[int, int, int]],
                 target: list[tuple[int, int, int]]) -> Image.Image:
    out = image.copy()
    pixels = out.load()
    for x in range(out.width):
        for y in range(out.height):
            *color, alpha = pixels[x, y]
            if tuple(color) == HAT_SHADOW:
                pixels[x, y] = (*target[HAT_SHADOW_SLOT], alpha)
                continue
            distances = [max(abs(a - b) for a, b in zip(color, slot)) for slot in source]
            if alpha and min(distances) <= PALETTE_TOLERANCE:
                pixels[x, y] = (*target[distances.index(min(distances))], alpha)
    return out


def body(sprites: Path, name: str, new_palette: str | None = None) -> tuple[Image.Image, str, tuple[int, int, int]]:
    """A body's sheet (an animation per row), the SpriteFrames resource that cuts it (file name left out), his colour."""
    colors = {}
    for owner in ("kirby", name):
        source = BODIES[owner]
        sheet = Image.open(sprites / source["sheet"]).convert("RGBA")
        idle = body_frame(sheet, source["animations"]["idle"][0], source["background"])
        colors[owner] = ImageColor.getrgb(source["skin"]) if "skin" in source else skin(idle)

    palettes = {p: palette(sprites, p) for p in PALETTES} if new_palette else {}
    rows = []
    for animation in BODIES["kirby"]["animations"]:
        owner = name if animation in BODIES[name]["animations"] else "kirby"
        source, color = BODIES[owner], colors[owner]
        sheet = Image.open(sprites / source["sheet"]).convert("RGBA")
        frames = []
        for rect, same in groupby(source["animations"][animation]):
            sprite = body_frame(sheet, rect, source["background"])
            center = body_center(sprite, color)
            if new_palette:
                drawn_with = SHEET_PALETTES.get(owner, "normal")
                sprite = swap_palette(sprite, palettes[drawn_with], palettes[new_palette])
            elif owner != name and not same_hue(color, colors[name]):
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
        looks = {name: sheet} | {
            variant: body(sprites, name, VARIANT_PALETTES[variant])[0] if variant in VARIANT_PALETTES
            else recolor(sheet, main_color, color)
            for variant, (base, color) in VARIANTS.items() if base == name}
        for look, image in looks.items():
            save(image, "sprites", f"{look}.png")
            drawn_with = VARIANT_PALETTES.get(look, SHEET_PALETTES.get(name, "normal"))
            (folder / f"{look}.tres").write_text(
                frames % look + f"metadata/palette = {list(PALETTES).index(drawn_with)}\n")
    return len(BODIES) + len(VARIANTS)


def palettes_image(sprites: Path) -> Image.Image:
    """The palettes, a row each, for the friends' colours (Friends/FriendColors.cs, shaders/kirby_palette.gdshader)."""
    rows = [palette(sprites, name) for name in PALETTES]
    image = Image.new("RGB", (len(rows[0]), len(rows)))
    image.putdata([color for row in rows for color in row])
    return image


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


def line_art(kirby: Image.Image, has_plain_eyes: bool = False) -> Image.Image:
    """Only his outline and his face, in light colours: for a black background. Plain eyes: without their glint, clearer when he
    runs."""
    drawn = Image.new("RGBA", kirby.size)
    for y in range(kirby.height):
        is_face = y < kirby.height * 0.6
        for x in range(kirby.width):
            red, green, blue, alpha = kirby.getpixel((x, y))
            if not alpha:
                continue
            if max(red, green, blue) < (40 if is_face else 110):  # Outline and eyes; also the edges of his feet, dark red
                drawn.putpixel((x, y), ImageColor.getrgb(LINES) + (255,))
            elif has_plain_eyes and is_face and min(red, green, blue) > 230:
                drawn.putpixel((x, y), ImageColor.getrgb(LINES) + (255,))
            elif is_face and red > 230 and green < 60 and x > kirby.width * 0.25:  # The feet are of the same colour
                drawn.putpixel((x, y), ImageColor.getrgb(CHEEKS) + (255,))
    return drawn


def waving(kirby: Image.Image, angle: int) -> Image.Image:
    """The line art of the frame where he faces us, with his arm up at that angle."""
    width, height = LINES_FRAME
    left, top = (width - kirby.width) // 2, height - kirby.height
    inside = set()
    for y in range(kirby.height):
        row = [x for x in range(kirby.width) if kirby.getpixel((x, y))[3]]
        # His left side has no arm in the way: the right one is its reflection
        last = min(row[-1], kirby.width - 1 - row[0]) if y < WAVE_ARM_ROWS else row[-1]
        inside |= {(x + left, y + top) for x in row if x <= last}
    shoulder = (WAVE_SHOULDER[0] + left, WAVE_SHOULDER[1] + top)
    reach = (math.cos(math.radians(angle)) * WAVE_ARM_LENGTH, -math.sin(math.radians(angle)) * WAVE_ARM_LENGTH)
    for y in range(height):
        for x in range(width):
            along = ((x - shoulder[0]) * reach[0] + (y - shoulder[1]) * reach[1]) / WAVE_ARM_LENGTH ** 2
            along = min(max(along, 0), 1)
            if math.dist((x, y), (shoulder[0] + reach[0] * along, shoulder[1] + reach[1] * along)) <= WAVE_ARM_RADIUS:
                inside.add((x, y))

    drawn = Image.new("RGBA", LINES_FRAME)
    lines = line_art(kirby)
    # The arm's old outline goes, not the face nor what's under it
    face = lines.crop((6, 3, kirby.width - 5, WAVE_ARM_ROWS))
    drawn.alpha_composite(face, (left + 6, top + 3))
    drawn.alpha_composite(lines.crop((0, WAVE_ARM_ROWS, kirby.width, kirby.height)), (left, top + WAVE_ARM_ROWS))
    color = ImageColor.getrgb(LINES) + (255,)
    for x, y in inside:
        if any(near not in inside for near in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1))):
            drawn.putpixel((x, y), color)
        elif y - top < WAVE_ARM_ROWS + 3 and x - left > kirby.width - 6:
            drawn.putpixel((x, y), (0, 0, 0, 0))
    for y in range(WAVE_MOUTH[1], WAVE_MOUTH[3]):
        for x in range(WAVE_MOUTH[0], WAVE_MOUTH[2]):
            if kirby.getpixel((x, y))[1] < 110:
                drawn.putpixel((x + left, y + top), color)
    return drawn


def transition_frames(sprites: Path) -> Image.Image:
    """One row: the wave, then the run."""
    sheet = find(sprites / "super_star_ultra", "Abilities - Kirby.png")
    background, (width, height) = BODIES["kirby"]["background"], LINES_FRAME
    frames = [waving(body_frame(sheet, WAVE, background), angle) for angle in WAVE_ANGLES]
    frames += [line_art(body_frame(sheet, rect, background), has_plain_eyes=True) for rect in RUN]
    strip = Image.new("RGBA", (width * len(frames), height))
    for i, frame in enumerate(frames):
        strip.paste(frame, (i * width + (width - frame.width) // 2, height - frame.height))
    return strip


def power_icon(sprite: Image.Image, size: int) -> Image.Image:
    """The sprite, as big as whole pixels allow, in the middle."""
    scale = size // max(sprite.size)
    sprite = sprite.resize((sprite.width * scale, sprite.height * scale), NEAREST)
    icon = Image.new("RGBA", (size, size))
    icon.paste(sprite, ((size - sprite.width) // 2, (size - sprite.height) // 2))
    return icon


def paint_splats(sprites: Path) -> Image.Image:
    sheet, background = find(sprites / "super_star_ultra", "Paint Kirby"), BODIES["paint"]["background"]
    image = Image.new("RGBA", (PAINT_CELL * len(PAINT_DROPS), PAINT_CELL * 2))
    for row, rects in enumerate((PAINT_DROPS, PAINT_SPLATS)):
        for column, rect in enumerate(rects):
            sprite = body_frame(sheet, rect, background)
            image.paste(sprite, (PAINT_CELL * column + (PAINT_CELL - sprite.width) // 2,
                                 PAINT_CELL * row + (PAINT_CELL - sprite.height) // 2))
    return image


def cutter_blade(sprites: Path) -> Image.Image:
    sheet, background = find(sprites / "super_star_ultra", "Cutter Kirby"), BODIES["cutter"]["background"]
    image = Image.new("RGBA", (CUTTER_CELL * len(CUTTER_BLADES), CUTTER_CELL))
    for column, rect in enumerate(CUTTER_BLADES):
        sprite = body_frame(sheet, rect, background)
        image.paste(sprite, (CUTTER_CELL * column + (CUTTER_CELL - sprite.width) // 2, (CUTTER_CELL - sprite.height) // 2))
    return image


def fighter_fire(sprites: Path) -> Image.Image:
    sheet, background = find(sprites / "super_star_ultra", "Fighter Kirby"), BODIES["fighter"]["background"]
    image = Image.new("RGBA", (FIGHTER_CELL * len(FIGHTER_FIRE[0]), FIGHTER_CELL * len(FIGHTER_FIRE)))
    for row, rects in enumerate(FIGHTER_FIRE):
        for column, rect in enumerate(rects):
            sprite = body_frame(sheet, rect, background)
            image.paste(sprite, (FIGHTER_CELL * column + (FIGHTER_CELL - sprite.width) // 2,
                                 FIGHTER_CELL * row + (FIGHTER_CELL - sprite.height) // 2))
    return image


def animal_claws(sprites: Path) -> Image.Image:
    sheet, background = find(sprites / "squeak_squad", "Animal Kirby"), BODIES["animal"]["background"]
    image = Image.new("RGBA", (ANIMAL_CELL * len(ANIMAL_CLAWS[0]), ANIMAL_CELL * len(ANIMAL_CLAWS)))
    for row, rects in enumerate(ANIMAL_CLAWS):
        for column, rect in enumerate(rects):
            sprite = body_frame(sheet, rect, background)
            image.paste(sprite, (ANIMAL_CELL * column + (ANIMAL_CELL - sprite.width) // 2,
                                 ANIMAL_CELL * row + (ANIMAL_CELL - sprite.height) // 2))
    return image


def stone_fists(sprites: Path) -> Image.Image:
    """Upside down: they point at the ground on the sheet, and the cards are uppercuts."""
    sheet, background = Image.open(sprites / BODIES["stone"]["sheet"]).convert("RGBA"), BODIES["stone"]["background"]
    image = Image.new("RGBA", (STONE_CELL * len(STONE_FISTS), STONE_CELL))
    for column, rect in enumerate(STONE_FISTS):
        sprite = body_frame(sheet, rect, background).transpose(Image.Transpose.FLIP_TOP_BOTTOM)
        image.paste(sprite, (STONE_CELL * column + (STONE_CELL - sprite.width) // 2, (STONE_CELL - sprite.height) // 2))
    return image


def beam_effects(sheet: Image.Image) -> Image.Image:
    rows = (BEAM_ORBS, [BEAM_SHOT, *BEAM_LIGHTNING])
    image = Image.new("RGBA", (BEAM_CELL * len(BEAM_ORBS), BEAM_CELL * len(rows)))
    for row, rects in enumerate(rows):
        for column, rect in enumerate(rects):
            sprite = body_frame(sheet, rect, BODIES["beam"]["background"])
            image.paste(sprite, (BEAM_CELL * column + (BEAM_CELL - sprite.width) // 2,
                                 BEAM_CELL * row + (BEAM_CELL - sprite.height) // 2))
    return image


def bomb_effects(sheet: Image.Image) -> Image.Image:
    image = Image.new("RGBA", (BOMB_CELL * len(BOMB_FUSES), BOMB_CELL * 2))
    for column, (fuse, explosion) in enumerate(zip(BOMB_FUSES, BOMB_EXPLOSION)):
        sprite = body_frame(sheet, fuse, BODIES["bomb"]["background"])
        image.paste(sprite, (BOMB_CELL * column + BOMB_RIGHT - sprite.width, BOMB_BOTTOM - sprite.height))
        sprite = body_frame(sheet, explosion, BODIES["bomb"]["background"])
        image.paste(sprite, (BOMB_CELL * column + (BOMB_CELL - sprite.width) // 2,
                             BOMB_CELL + (BOMB_CELL - sprite.height) // 2))
    return image


def cooking_pot(sheet: Image.Image) -> Image.Image:
    width, height = COOK_POTS[0][2] - COOK_POTS[0][0], COOK_POTS[0][3] - COOK_POTS[0][1]
    image = Image.new("RGBA", (width * len(COOK_POTS), height))
    for column, rect in enumerate(COOK_POTS):
        image.paste(body_frame(sheet, rect, BODIES["cook"]["background"]), (width * column, 0))
    return image


def outline_of(icon: Image.Image) -> Image.Image:
    """The icon's shape in white, 2 pixels bigger."""
    image = Image.new("RGBA", icon.size, "#ffffff")
    image.putalpha(icon.getchannel("A").filter(ImageFilter.MaxFilter(5)))
    return image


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
        if art in CARD_CROPS:
            image = image.crop(CARD_CROPS[art])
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

    potion_outline = Image.new("RGBA", (64, 64))
    potion_outline.paste("#ffffff", (0, 0), disc(64))
    save(potion_outline, "potions", "ability_star_outline.png")

    bodies = save_bodies(project / "sprites")
    save(palettes_image(project / "sprites"), "sprites", "palettes.png")

    background = find(project / "sprites" / "nightmare_in_dream_land", "Backgrounds.png").crop(SELECT_BACKGROUND)
    kirby = select_kirby(project / "sprites")
    save(background, "charselect", "background.png")
    save(kirby, "charselect", "kirby.png")
    save(portrait(background, kirby, locked=False), "charui", "char_select_kirby.png")
    save(portrait(background, kirby, locked=True), "charui", "char_select_kirby_locked.png")
    save(transition_frames(project / "sprites"), "transition", "kirby_lines.png")
    plain = BODIES["kirby"]
    sheet = Image.open(project / "sprites" / plain["sheet"]).convert("RGBA")
    mouthful = body_frame(sheet, plain["animations"]["full"][0], plain["background"])
    save(power_icon(mouthful, 64), "powers", "inhaled_power.png")
    save(power_icon(mouthful, 256), "powers", "big", "inhaled_power.png")
    stone = BODIES["stone"]
    rock = body_frame(Image.open(project / "sprites" / stone["sheet"]).convert("RGBA"), STONE_ROCK, stone["background"])
    save(power_icon(rock, 64), "powers", "hard_as_stone_power.png")
    save(power_icon(rock, 256), "powers", "big", "hard_as_stone_power.png")
    save(paint_splats(project / "sprites"), "vfx", "paint_splats.png")
    save(cutter_blade(project / "sprites"), "vfx", "cutter_blade.png")
    save(fighter_fire(project / "sprites"), "vfx", "fighter_fire.png")
    save(animal_claws(project / "sprites"), "vfx", "animal_claws.png")
    save(stone_fists(project / "sprites"), "vfx", "stone_fist.png")
    beam = Image.open(project / "sprites" / BODIES["beam"]["sheet"]).convert("RGBA")
    save(beam_effects(beam), "vfx", "beam_effects.png")
    for name, rect in BEAM_ICONS.items():
        icon = body_frame(beam, rect, BODIES["beam"]["background"])
        save(power_icon(icon, 64), "powers", f"{name}.png")
        save(power_icon(icon, 256), "powers", "big", f"{name}.png")
    bomb = Image.open(project / "sprites" / BODIES["bomb"]["sheet"]).convert("RGBA")
    save(bomb_effects(bomb), "vfx", "bomb_effects.png")
    for name, rect in BOMB_ICONS.items():
        icon = body_frame(bomb, rect, BODIES["bomb"]["background"])
        save(power_icon(icon, 64), "powers", f"{name}.png")
        save(power_icon(icon, 256), "powers", "big", f"{name}.png")
    cook = Image.open(project / "sprites" / BODIES["cook"]["sheet"]).convert("RGBA")
    save(cooking_pot(cook), "vfx", "cooking_pot.png")
    leftovers = body_frame(cook, COOK_LEFTOVERS, BODIES["cook"]["background"])
    save(power_icon(leftovers, 64), "potions", "leftovers.png")
    save(power_icon(leftovers, 256), "potions", "big", "leftovers.png")
    save(outline_of(power_icon(leftovers, 64)), "potions", "leftovers_outline.png")
    save(Image.open(project / "hud" / "ouch.png").convert("RGBA"), "ui", "ouch.png")
    print(f"{len(CARDS)} cards, {len(icons)} ability icons, {bodies} bodies and UI images written to {OUT}")


if __name__ == "__main__":
    main()
