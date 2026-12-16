"""Verify these public inputs and optionally generate VPAI config and language data."""
import argparse
import json
from pathlib import Path
import re

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
SYSTEM = "jp.unisakistudio.posingsystem"
LANGUAGES = set("ja en fr it zh-Hans zh-Hant ko th de es pt pt-BR ru uk pl nl sv da fi nb cs tr id vi hi bn ta te ar he".split())


def unique(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError(f"Duplicate JSON key: {key!r}")
        result[key] = value
    return result


def load(path):
    return json.loads(path.read_text("utf-8-sig"), object_pairs_hook=unique)


def require(ok, message):
    if not ok:
        raise ValueError(message)


def inputs():
    settings = load(HERE / "setup.json")
    listing = load(ROOT / "source.json")
    product = listing["id"]
    manifest = load(ROOT / "Packages" / product / "package.json")
    title = manifest["displayName"]
    require(product == manifest["name"] and listing["name"] == title, "Wrong product in listing")
    require(settings["product"] == manifest["repo"].rsplit("/", 1)[-1], "Different GitHub repository")
    require(settings["displayName"] == title, "Different product title")
    config = settings["config"]
    require(re.fullmatch(r"\d+\.\d+\.\d+", manifest["version"]), "The public installer requires a stable release")
    major = manifest["version"].split(".")[0]
    dependencies = {product: major + ".x.x", SYSTEM: manifest["vpmDependencies"][SYSTEM]}
    require(config["vpmDependencies"] == dependencies, "Version ranges differ from package.json")
    require(config["vpmRepositories"] == [listing["url"], "https://vpm.nadena.dev/vpm.json"], "Wrong repository URLs")
    require(config["includePrerelease"] is False, "Pre-release install enabled")
    require(set(config) == {"vpmDependencies", "vpmRepositories", "includePrerelease"}, "Unexpected installer options")

    table = load(HERE / "bootstrap.json")
    labels = load(ROOT / "Tools/Localization/product.translations.json")
    native = {key for key in labels["en"] if key.startswith((title + "追加", title + "ライセンス"))}
    require(native and native <= set(table), "Missing menu captions")
    aliases = {}
    translations = {language: {} for language in sorted(LANGUAGES - {"en"})}
    for key, row in table.items():
        require(set(row) == LANGUAGES and row["ja"] == key, "Missing language or incorrect Japanese text: " + key)
        require(title in key and labels["en"][title] in row["en"], "Wrong product in " + key)
        require(row["en"] not in aliases.values(), "Ambiguous source alias: " + key)
        aliases[key] = row["en"]
        for code, value in row.items():
            require(value and value.strip() == value, "Blank or untrimmed translation: " + code)
            if code != "ja":
                require(not re.search(r"[\u3041-\u3096\u30a1-\u30f6]", value), "Untranslated key: " + code)
                if key in native:
                    require(labels[code][key] == value and not re.search(r"[/\r\n]", value), "Invalid native menu: " + code)
            if code != "en":
                translations[code][row["en"]] = value
    return config, {"aliases": aliases, "translations": translations}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    group = parser.add_mutually_exclusive_group()
    group.add_argument("--check", action="store_true", help="validate without writing files (default)")
    group.add_argument("--output", type=Path, help="empty output folder outside this repository")
    args = parser.parse_args()
    config, overlay = inputs()
    result = {"config.json": config, "bootstrap.overlay.json": overlay}
    if args.output:
        dest = args.output.resolve()
        require(dest != ROOT and ROOT not in dest.parents, "Use a build directory outside the repository")
        dest.mkdir(parents=True, exist_ok=True)
        require(not any(dest.iterdir()), "Output folder is not empty")
        for filename, value in result.items():
            path = dest / filename
            path.write_bytes((json.dumps(value, ensure_ascii=False, indent=2) + "\n").encode("utf-8"))
            require(load(path) == value, filename)
    print("Validated stable VPM config,", len(overlay["aliases"]), "keys x", len(LANGUAGES), "languages")


if __name__ == "__main__":
    main()
