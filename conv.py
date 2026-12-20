from pathlib import Path

fdir=Path(".")
for path in fdir.iterdir():
    if path.is_file() and path.suffix.lower() == ".jpeg":
        new_path = path.with_suffix(".webp")
        if not new_path.exists():
            path.rename(new_path)
