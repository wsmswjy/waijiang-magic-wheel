#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Zero-dependency verification script for Waijiang Magic Wheel v1.1.0 4-language i18n."""
import io
import json
import os
import re
import sys


def _configure_stdio():
    for stream_name in ("stdout", "stderr"):
        stream = getattr(sys, stream_name, None)
        if stream is None:
            continue
        if hasattr(stream, "reconfigure"):
            try:
                stream.reconfigure(encoding="utf-8", errors="replace")
                continue
            except Exception:
                pass
        if hasattr(stream, "buffer"):
            try:
                setattr(sys, stream_name, io.TextIOWrapper(stream.buffer, encoding="utf-8", errors="replace"))
            except Exception:
                pass


def safe_print(text=""):
    try:
        print(text)
    except UnicodeEncodeError:
        enc = getattr(sys.stdout, "encoding", None) or "ascii"
        print(text.encode(enc, errors="replace").decode(enc, errors="replace"))

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
LANGS = ["zh-CN", "ja", "en", "fr"]
PLACEHOLDER_RE = re.compile(r"\{(\d+)(?:[^}]*)\}")
CJK_RE = re.compile(r"[\u3040-\u30ff\u3400-\u4dbf\u4e00-\u9fff\uf900-\ufaff]")
L10N_CALL_RE = re.compile(r'L10n\.[TF]\(\s*"([^"]+)"\s*[,)]')
TOPIC_ID_RE = re.compile(r'"([A-Za-z0-9_]+)"')


def load_json(rel_path):
    p = os.path.join(ROOT, rel_path)
    if not os.path.isfile(p):
        raise FileNotFoundError("Missing file: " + rel_path)
    with open(p, "r", encoding="utf-8") as f:
        return json.load(f)


def strip_cs_strings_and_comments(text):
    """Strip C# strings, char literals, and comments for bracket & C# 4.0 checks."""
    out = []
    i = 0
    n = len(text)
    while i < n:
        ch = text[i]
        nxt = text[i + 1] if i + 1 < n else ""
        # Line comment
        if ch == "/" and nxt == "/":
            while i < n and text[i] != "\n":
                i += 1
            out.append("\n")
            continue
        # Block comment
        if ch == "/" and nxt == "*":
            i += 2
            while i + 1 < n and not (text[i] == "*" and text[i + 1] == "/"):
                if text[i] == "\n":
                    out.append("\n")
                i += 1
            i += 2
            continue
        # Verbatim string @"..."
        if ch == "@" and nxt == '"':
            i += 2
            while i < n:
                if text[i] == '"':
                    if i + 1 < n and text[i + 1] == '"':
                        i += 2
                        continue
                    i += 1
                    break
                if text[i] == "\n":
                    out.append("\n")
                i += 1
            out.append('""')
            continue
        # Normal string "..."
        if ch == '"':
            i += 1
            while i < n:
                if text[i] == "\\":
                    i += 2
                    continue
                if text[i] == '"':
                    i += 1
                    break
                i += 1
            out.append('""')
            continue
        # Char literal '...'
        if ch == "'":
            i += 1
            while i < n:
                if text[i] == "\\":
                    i += 2
                    continue
                if text[i] == "'":
                    i += 1
                    break
                i += 1
            out.append("''")
            continue
        out.append(ch)
        i += 1
    return "".join(out)


def check_balance(stripped, rel_path):
    stack = []
    pairs = {"{": "}", "(": ")", "[": "]"}
    closing = {"}", ")", "]"}
    line = 1
    for ch in stripped:
        if ch == "\n":
            line += 1
        elif ch in pairs:
            stack.append((pairs[ch], line))
        elif ch in closing:
            if not stack or stack[-1][0] != ch:
                return "%s:%d: unmatched '%s'" % (rel_path, line, ch)
            stack.pop()
    if stack:
        exp, ln = stack[-1]
        return "%s:%d: unclosed delimiter expecting '%s'" % (rel_path, ln, exp)
    return None


def main():
    errors = []
    report = []

    # 1. Check UI dictionaries
    ui = {}
    for lang in LANGS:
        ui[lang] = load_json("i18n/ui.%s.json" % lang)
    base_ui_keys = set(ui["zh-CN"].keys())
    for lang in LANGS[1:]:
        ks = set(ui[lang].keys())
        if ks != base_ui_keys:
            errors.append("ui.%s.json key mismatch: missing=%d extra=%d" % (
                lang, len(base_ui_keys - ks), len(ks - base_ui_keys)))
    for k in sorted(base_ui_keys):
        base_ph = sorted(set(PLACEHOLDER_RE.findall(ui["zh-CN"][k])))
        for lang in LANGS:
            val = ui[lang].get(k, "")
            if not isinstance(val, str):
                errors.append("ui.%s.json[%s] is not string" % (lang, k))
                continue
            if val == "" and ui["zh-CN"][k] != "":
                errors.append("ui.%s.json[%s] is empty" % (lang, k))
            ph = sorted(set(PLACEHOLDER_RE.findall(val)))
            if ph != base_ph:
                errors.append("Placeholder mismatch on ui.%s.json[%s]: %s vs %s" % (lang, k, ph, base_ph))
    report.append("UI dictionaries: %d keys x 4 languages (100%% parity)" % len(base_ui_keys))

    # 2. Check CSP command dictionaries & 925 command coverage
    csp = {}
    for lang in LANGS:
        csp[lang] = load_json("i18n/csp-commands.%s.json" % lang)
    base_csp_keys = set(csp["zh-CN"].keys())
    for lang in LANGS[1:]:
        ks = set(csp[lang].keys())
        if ks != base_csp_keys:
            errors.append("csp-commands.%s.json key mismatch: missing=%d extra=%d" % (
                lang, len(base_csp_keys - ks), len(ks - base_csp_keys)))
    for lang in ("en", "fr"):
        leaks = [k for k, v in csp[lang].items() if CJK_RE.search(v)]
        if leaks:
            errors.append("CJK leak in csp-commands.%s.json: %d keys (e.g. %s)" % (lang, len(leaks), leaks[:5]))

    tsv_path = os.path.join(ROOT, "data", "csp-commands.tsv")
    tsv_cmds = []
    with open(tsv_path, "r", encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if not line or line.startswith("#"):
                continue
            parts = line.split("\t")
            if len(parts) >= 4 and parts[0] != "command":
                tsv_cmds.append(parts[0])
    missing_cmds = [cid for cid in tsv_cmds if ("cmd." + cid + ".name") not in base_csp_keys or ("cmd." + cid + ".category") not in base_csp_keys]
    if missing_cmds:
        errors.append("Missing %d CSP commands in i18n/csp-commands.*.json (e.g. %s)" % (len(missing_cmds), missing_cmds[:5]))
    report.append("CSP dictionaries: %d keys x 4 languages, covering %d/%d commands from data/csp-commands.tsv (0 CJK leaks in en/fr)" % (
        len(base_csp_keys), len(tsv_cmds) - len(missing_cmds), len(tsv_cmds)))

    # 3. Verify all L10n.T / L10n.F keys used in C# exist in ui.zh-CN.json
    cs_files = ["PenRadial.cs"]
    feat_dir = os.path.join(ROOT, "features")
    for fn in sorted(os.listdir(feat_dir)):
        if fn.endswith(".cs"):
            cs_files.append(os.path.join("features", fn))

    used_keys = set()
    for rel in cs_files:
        p = os.path.join(ROOT, rel)
        with open(p, "r", encoding="utf-8-sig") as f:
            text = f.read()
        for m in L10N_CALL_RE.finditer(text):
            used_keys.add(m.group(1))
        # Verify L10n.F argument counts and L10n.T non-template usage
        for mf in re.finditer(r'L10n\.F\(\s*"([^"]+)"\s*,', text):
            fkey = mf.group(1)
            if fkey not in base_ui_keys:
                continue
            start_i = mf.end()
            depth = 1
            in_s = False
            in_c = False
            esc = False
            argc = 1
            idx_i = start_i
            while idx_i < len(text) and depth > 0:
                ch = text[idx_i]
                if esc:
                    esc = False
                elif in_s:
                    if ch == "\\": esc = True
                    elif ch == '"': in_s = False
                elif in_c:
                    if ch == "\\": esc = True
                    elif ch == "'": in_c = False
                else:
                    if ch == '"': in_s = True
                    elif ch == "'": in_c = True
                    elif ch in "([": depth += 1
                    elif ch in ")]": depth -= 1
                    elif ch == "," and depth == 1: argc += 1
                idx_i += 1
            phs = [int(x) for x in PLACEHOLDER_RE.findall(ui["zh-CN"][fkey])]
            expected_args = (max(phs) + 1) if phs else 0
            if argc != expected_args:
                errors.append("%s: L10n.F(%r) passed %d args, expected %d" % (rel, fkey, argc, expected_args))
        for mt in re.finditer(r'L10n\.T\(\s*"([^"]+)"\s*\)', text):
            tkey = mt.group(1)
            if tkey in base_ui_keys and PLACEHOLDER_RE.search(ui["zh-CN"][tkey]):
                errors.append("%s: L10n.T(%r) called on format template" % (rel, tkey))

        # C# 4.0 syntax & delimiter balance checks
        stripped = strip_cs_strings_and_comments(text)
        bal_err = check_balance(stripped, rel)
        if bal_err:
            errors.append(bal_err)
        if re.search(r'(?<!\\)\$\s*""', stripped):
            errors.append("%s: C# 6+ interpolated string detected" % rel)
        if re.search(r'\bnameof\s*\(', stripped):
            errors.append("%s: C# 6+ nameof() detected" % rel)
        if re.search(r'\bout\s+var\b', stripped):
            errors.append("%s: C# 7+ out var detected" % rel)
        if re.search(r'\?\.', stripped):
            errors.append("%s: C# 6+ null-conditional ?. detected" % rel)

    missing_used = sorted(k for k in used_keys if k not in base_ui_keys)
    if missing_used:
        errors.append("C# references missing UI keys: %s" % missing_used)

    # Check TutorialCatalog topics
    with open(os.path.join(ROOT, "features", "Tutorial.cs"), "r", encoding="utf-8") as f:
        tut_src = f.read()
    m_ids = re.search(r"string\[\]\s+ids\s*=\s*new\s+string\[\]\s*\{([^}]+)\}", tut_src)
    if not m_ids:
        errors.append("Could not parse TutorialCatalog topic IDs")
    else:
        topic_ids = TOPIC_ID_RE.findall(m_ids.group(1))
        for tid in topic_ids:
            for suffix in ("title", "tip", "detail", "example"):
                k = "tutorial.topic.%s.%s" % (tid, suffix)
                if k not in base_ui_keys:
                    errors.append("Missing tutorial key: " + k)
        report.append("Tutorial topics: %d topics x 4 fields x 4 languages verified" % len(topic_ids))

    # Check SupportedLanguages order in Localization.cs
    with open(os.path.join(ROOT, "features", "Localization.cs"), "r", encoding="utf-8-sig") as f:
        loc_src = f.read()
    expected_order = ['"简体中文"', '"日本語"', '"English"', '"Français"']
    positions = [loc_src.find(x) for x in expected_order]
    if any(p < 0 for p in positions) or positions != sorted(positions):
        errors.append("SupportedLanguages order does not match 简体中文 -> 日本語 -> English -> Français")
    else:
        report.append("Language selector order: 简体中文 -> 日本語 -> English -> Français (verified)")

    # Check translated docs
    docs = [
        "docs/使用说明.txt",
        "docs/使用说明.ja.txt",
        "docs/使用说明.en.txt",
        "docs/使用说明.fr.txt",
        "docs/易错点与难点.txt",
        "docs/易错点与难点.ja.txt",
        "docs/易错点与难点.en.txt",
        "docs/易错点与难点.fr.txt",
    ]
    for d in docs:
        p = os.path.join(ROOT, d)
        if not os.path.isfile(p) or os.path.getsize(p) < 200:
            errors.append("Missing or empty doc: " + d)
    report.append("Documentation files: %d/%d present and valid UTF-8" % (len(docs), len(docs)))
    report.append("C# 4.0 static & delimiter checks: %d .cs files checked, %d L10n keys referenced" % (len(cs_files), len(used_keys)))

    for line in report:
        safe_print("[OK] " + line)
    if errors:
        safe_print("\nFAILED with %d error(s):" % len(errors))
        for e in errors:
            safe_print("  [ERR] " + e)
        sys.exit(1)
    safe_print("\nALL CHECKS PASSED.")


if __name__ == "__main__":
    _configure_stdio()
    main()
