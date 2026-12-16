"""Build the Unity product catalog offline, or compare the checked-in file with --check."""
import argparse
import json
from pathlib import Path
import re


HERE = Path(__file__).resolve().parent
PRODUCT = "jp.unisakistudio.kawaiisitting"
EDITOR = HERE.parents[1] / "Packages" / PRODUCT / "Editor"
OUTPUT = EDITOR / "Localization" / "translations.json"
LANGUAGES = frozenset("en fr it zh-Hans zh-Hant ko th de es pt pt-BR ru uk pl nl sv da fi nb cs tr id vi hi bn ta te ar he".split())


def unique(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError(f"Duplicate JSON key: {key!r}")
        result[key] = value
    return result


def load(name):
    return json.loads((HERE / name).read_text("utf-8-sig"), object_pairs_hook=unique)


def render():
    table = load("product.translations.json")
    names = load("display-names.json")
    display = sorted(set(names["poses"] + names["menus"]))
    if len(display) != len(names["poses"]) + len(names["menus"]):
        raise ValueError("Duplicate display name")
    if set(table) != LANGUAGES:
        raise ValueError(f"Incorrect language inventory: {sorted(LANGUAGES ^ set(table))}")
    required = set(table["en"])
    if not required.issuperset(display):
        raise ValueError(f"Missing display names: {set(display) - required}")
    for language, entries in table.items():
        if set(entries) != required:
            raise ValueError(f"Unexpected or missing keys: {language} {required ^ set(entries)}")
        for key, value in entries.items():
            if not isinstance(value, str) or not value.strip() or value.strip() != value:
                raise ValueError(f"Blank or invalid translation: {language} {key}")
            shared_hanzi = language == "zh-Hant" and key == "姿勢設定"
            if (value == key and not shared_hanzi) or re.search(r"[\u3041-\u3096\u30a1-\u30f6]", value):
                raise ValueError(f"Untranslated source: {language} {key}")
            placeholders = r"\{\d+(?:[,:][^}]*)?\}"
            if sorted(re.findall(placeholders, key)) != sorted(re.findall(placeholders, value)):
                raise ValueError(f"Changed placeholders: {language} {key}")
    product = dict(product=PRODUCT, displayNames=display,
                   languages=[dict(code=language, entries=[dict(key=key, value=value) for key, value in sorted(entries.items())])
                              for language, entries in sorted(table.items())])
    return json.dumps(product, ensure_ascii=False, indent=2) + "\n"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true", help="check only, without writing anything")
    options = parser.parse_args()
    content = render()
    if options.check:
        if OUTPUT.read_text("utf-8-sig") != content:
            raise SystemExit("Stale catalog. Run python Tools/Localization/build_catalog.py")
    else:
        OUTPUT.write_bytes(content.encode("utf-8"))
    catalog = json.loads(content)
    print(PRODUCT, len(catalog["displayNames"]), "display names,", len(catalog["languages"][0]["entries"]),
          "keys x 29 languages + Japanese source")


if __name__ == "__main__":
    main()
