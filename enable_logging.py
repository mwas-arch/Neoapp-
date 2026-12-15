from pathlib import Path

config = Path("web.config")

if not config.exists():
    raise FileNotFoundError("web.config was not found.")

content = config.read_text(encoding="utf-8")

if 'stdoutLogEnabled="false"' not in content:
    raise ValueError("Expected stdoutLogEnabled setting was not found.")

content = content.replace(
    'stdoutLogEnabled="false"',
    'stdoutLogEnabled="true"',
    1
)

config.write_text(content, encoding="utf-8")

print("web.config updated successfully.")
