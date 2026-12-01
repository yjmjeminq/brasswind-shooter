"""Windows 검수 화면과 같은 커밋의 기준 캡처에서 정적인 UI 영역을 대조한다."""
import argparse
import io
import json
from functools import lru_cache
from pathlib import Path
import subprocess
import zipfile

import numpy as np
from PIL import Image


ROOT = Path(__file__).resolve().parents[1]
PILOTS = {
    "title": (82, 75, 540, 147),
    "left portrait": (113, 258, 303, 454),
    "right portrait": (681, 258, 866, 454),
    "launch": (945, 576, 1162, 612),
}
COMBAT = {
    "stage name": (18, 12, 334, 43),
    "lives": (394, 12, 457, 43),
    "score label": (1047, 12, 1130, 43),
}
BOSS = {**COMBAT, "boss name": (18, 58, 270, 83)}
RESULT = {"heading": (383, 230, 897, 295), "action": (462, 371, 822, 409)}
REGIONS = {
    "01-pilot-select": PILOTS, "02-pilot-two": PILOTS,
    "03-flight": COMBAT, "08-stage-2": COMBAT, "08-stage-3": COMBAT,
    "04-boss": BOSS, "04-boss-2": BOSS, "04-boss-3": BOSS,
    "05-pause": RESULT, "06-game-over": RESULT, "09-clear": RESULT,
}


@lru_cache(maxsize=1)
def reference_frames(revision):
    folder = "qa/screenshots/player-tests"
    archive = subprocess.check_output(["git", "archive", "--format=zip", revision, folder], cwd=ROOT)
    with zipfile.ZipFile(io.BytesIO(archive)) as frames:
        return {name: Image.open(io.BytesIO(frames.read(f"{folder}/{name}.png"))).convert("RGB")
                for name in REGIONS}


def signature(frame, rect):
    # 글꼴 힌팅과 반 픽셀 반올림 차이를 줄이되 작은 화면에서 사라진 요소는 드러나게 한다.
    scale = min(frame.width / 1280, frame.height / 720)
    left = (frame.width - 1280 * scale) / 2
    top = (frame.height - 720 * scale) / 2
    box = (round(left + rect[0] * scale), round(top + rect[1] * scale),
           round(left + rect[2] * scale), round(top + rect[3] * scale))
    size = (max(4, (rect[2] - rect[0]) // 4), max(4, (rect[3] - rect[1]) // 4))
    patch = np.asarray(frame.crop(box).resize(size, Image.Resampling.BOX), dtype=np.float32)
    return (patch - patch.mean(axis=(0, 1))).ravel()


def compare(reference, actual):
    expected = float(np.linalg.norm(reference))
    observed = float(np.linalg.norm(actual))
    match = float(np.dot(reference, actual)) / (expected * observed) if expected and observed else 0.0
    return {"similarity": round(match, 4), "contrast": round(observed / expected, 4) if expected else 0.0}


def measure(revision, directory):
    reference = reference_frames(revision)
    scores = {}
    for name, regions in REGIONS.items():
        with Image.open(directory / (name + ".png")) as image:
            actual = image.convert("RGB")
        for label, rect in regions.items():
            scores[f"{name}/{label}"] = compare(signature(reference[name], rect), signature(actual, rect))
    return scores


def failures(scores):
    return [name for name, values in scores.items()
            if values["similarity"] < (.90 if name.endswith("portrait") else .75)
            or values["contrast"] < .50]


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("revision")
    parser.add_argument("frames", type=Path)
    options = parser.parse_args()
    scores = measure(options.revision, options.frames)
    print(json.dumps(scores, indent=2))
    raise SystemExit(bool(failures(scores)))
