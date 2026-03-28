#!/usr/bin/env python3
# Deobfuscate decompiled C# files by replacing Malayalam/Unicode identifiers
# with readable ASCII placeholders. Creates a mapping file and .clean.cs output.
# Uses character-level scanning for performance on large files (20MB+).

import os
import json
import argparse
from collections import OrderedDict

DEFAULT_INPUT_DIR = r"D:\starsavior-extractor-app\engine\decompiled"
DEFAULT_OUTPUT_DIR = r"D:\starsavior-extractor-app\engine\decompiled_clean"

MALAYALAM_START = 0x0D00
MALAYALAM_END = 0x0D7F
ZWJ = 0x200D
ZWNJ = 0x200C


def is_malayalam(c):
    cp = ord(c)
    return MALAYALAM_START <= cp <= MALAYALAM_END or cp == ZWJ or cp == ZWNJ


def is_ident_char(c):
    if c == "_":
        return True
    cp = ord(c)
    if 0x30 <= cp <= 0x39:
        return True
    if 0x41 <= cp <= 0x5A or 0x61 <= cp <= 0x7A:
        return True
    if MALAYALAM_START <= cp <= MALAYALAM_END or cp == ZWJ or cp == ZWNJ:
        return True
    if 0x410 <= cp <= 0x42F or 0x430 <= cp <= 0x44F:
        return True
    if cp >= 0x80:
        return True
    return False


def scan_identifiers(content):
    identifiers = set()
    i = 0
    n = len(content)
    in_string = False
    string_char = None
    in_line_comment = False
    in_block_comment = False
    in_verbatim = False

    while i < n:
        c = content[i]

        if in_verbatim:
            if c == '"' and i + 1 < n and content[i + 1] == '"':
                i += 2
                continue
            if c == '"':
                in_verbatim = False
            i += 1
            continue

        if in_line_comment:
            if c == "\n":
                in_line_comment = False
            i += 1
            continue

        if in_block_comment:
            if c == "*" and i + 1 < n and content[i + 1] == "/":
                in_block_comment = False
                i += 2
                continue
            i += 1
            continue

        if in_string:
            if c == "\\" and i + 1 < n:
                i += 2
                continue
            if c == string_char:
                in_string = False
            i += 1
            continue

        if c == "@" and i + 1 < n and content[i + 1] == '"':
            in_verbatim = True
            i += 2
            continue

        if c == "/" and i + 1 < n:
            if content[i + 1] == "/":
                in_line_comment = True
                i += 2
                continue
            if content[i + 1] == "*":
                in_block_comment = True
                i += 2
                continue

        if c == '"' or c == "'":
            in_string = True
            string_char = c
            i += 1
            continue

        if is_ident_char(c):
            start = i
            has_malayalam = False
            while i < n and is_ident_char(content[i]):
                if is_malayalam(content[i]):
                    has_malayalam = True
                i += 1
            if has_malayalam:
                identifiers.add(content[start:i])
        else:
            i += 1

    return identifiers


def build_mapping(all_identifiers):
    mapping = OrderedDict()
    idx = 1
    for ident in sorted(all_identifiers):
        mapping[ident] = f"OBF_{idx:04d}"
        idx += 1
    return mapping


def apply_mapping(content, mapping):
    result = []
    i = 0
    n = len(content)
    in_string = False
    string_char = None
    in_line_comment = False
    in_block_comment = False
    in_verbatim = False

    while i < n:
        c = content[i]

        if in_verbatim:
            if c == '"' and i + 1 < n and content[i + 1] == '"':
                result.append('""')
                i += 2
                continue
            if c == '"':
                in_verbatim = False
            result.append(c)
            i += 1
            continue

        if in_line_comment:
            if c == "\n":
                in_line_comment = False
            result.append(c)
            i += 1
            continue

        if in_block_comment:
            if c == "*" and i + 1 < n and content[i + 1] == "/":
                in_block_comment = False
                result.append("*/")
                i += 2
                continue
            result.append(c)
            i += 1
            continue

        if in_string:
            if c == "\\" and i + 1 < n:
                result.append(c)
                result.append(content[i + 1])
                i += 2
                continue
            if c == string_char:
                in_string = False
            result.append(c)
            i += 1
            continue

        if c == "@" and i + 1 < n and content[i + 1] == '"':
            in_verbatim = True
            result.append('@"')
            i += 2
            continue

        if c == "/" and i + 1 < n:
            if content[i + 1] == "/":
                in_line_comment = True
                result.append("//")
                i += 2
                continue
            if content[i + 1] == "*":
                in_block_comment = True
                result.append("/*")
                i += 2
                continue

        if c == '"' or c == "'":
            in_string = True
            string_char = c
            result.append(c)
            i += 1
            continue

        if is_ident_char(c):
            start = i
            has_malayalam = False
            while i < n and is_ident_char(content[i]):
                if is_malayalam(content[i]):
                    has_malayalam = True
                i += 1
            token = content[start:i]
            if has_malayalam and token in mapping:
                result.append(mapping[token])
            else:
                result.append(token)
        else:
            result.append(c)
            i += 1

    return "".join(result)


def main():
    parser = argparse.ArgumentParser(description="Deobfuscate decompiled C# files")
    parser.add_argument("--input-dir", default=DEFAULT_INPUT_DIR)
    parser.add_argument("--output-dir", default=DEFAULT_OUTPUT_DIR)
    args = parser.parse_args()

    input_dir = args.input_dir
    output_dir = args.output_dir

    cs_files = []
    for root, dirs, files in os.walk(input_dir):
        for f in files:
            if f.endswith(".cs"):
                cs_files.append(os.path.join(root, f))

    if not cs_files:
        print(f"No .cs files found in {input_dir}")
        return

    print(f"Found {len(cs_files)} .cs files to process")

    all_identifiers = set()
    per_file_counts = {}
    file_contents = {}

    for filepath in cs_files:
        rel = os.path.relpath(filepath, input_dir)
        print(f"  Scanning: {rel}")
        with open(filepath, "r", encoding="utf-8") as f:
            content = f.read()
        file_contents[filepath] = content
        ids = scan_identifiers(content)
        per_file_counts[rel] = len(ids)
        all_identifiers.update(ids)
        print(f"    -> {len(ids)} obfuscated identifiers")

    print(f"\nTotal unique obfuscated identifiers: {len(all_identifiers)}")

    mapping = build_mapping(all_identifiers)

    os.makedirs(output_dir, exist_ok=True)

    mapping_path = os.path.join(output_dir, "identifier_mapping.json")
    with open(mapping_path, "w", encoding="utf-8") as f:
        json.dump(mapping, f, indent=2, ensure_ascii=False)
    print(f"Mapping saved to: {mapping_path}")

    total_replacements = 0
    for filepath in cs_files:
        rel = os.path.relpath(filepath, input_dir)
        out_path = os.path.join(output_dir, rel)
        print(f"  Cleaning: {rel} ...", end="", flush=True)
        content = file_contents[filepath]
        clean = apply_mapping(content, mapping)

        os.makedirs(os.path.dirname(out_path), exist_ok=True)
        with open(out_path, "w", encoding="utf-8") as f:
            f.write(clean)
        total_replacements += per_file_counts[rel]
        print(f" done ({per_file_counts[rel]} identifiers)")

    print(
        f"\nDone! {len(cs_files)} files cleaned, {total_replacements} total replacements"
    )
    print(f"Clean files in: {output_dir}")
    print(f"Mapping: {mapping_path}")
    print(f"To give real names: edit mapping.json values, re-run to regenerate.")


if __name__ == "__main__":
    main()
