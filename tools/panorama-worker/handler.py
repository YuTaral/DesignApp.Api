"""Render one self-contained glTF room. Accept embedded assets only and limit resource use."""
import base64
import gzip
import io
import json
from pathlib import Path
import struct
import subprocess
import tempfile
import runpod

MAX_INPUT = 6_000_000
MAX_EXPANDED = 80_000_000


def unpack(encoded):
    if len(encoded) > MAX_INPUT * 4 // 3:
        raise ValueError("Room package too large")
    with gzip.GzipFile(fileobj=io.BytesIO(base64.b64decode(encoded, validate=True))) as stream:
        raw = stream.read(MAX_EXPANDED + 1)
    if len(raw) > MAX_EXPANDED or len(raw) < 20:
        raise ValueError("Invalid room size")
    magic, version, length, json_size, chunk = struct.unpack_from("<4sIII4s", raw)
    if magic != b"glTF" or version != 2 or length != len(raw) or chunk != b"JSON":
        raise ValueError("Invalid room header")
    doc = json.loads(raw[20:20+json_size])
    if len(doc.get("cameras", [])) != 1 or len(doc.get("nodes", [])) > 30000:
        raise ValueError("Invalid room scene")
    if any("uri" in entry for kind in ("buffers", "images") for entry in doc.get(kind, [])):
        raise ValueError("Room assets must be embedded")
    return raw


def handler(job):
    raw = unpack(job["input"]["scene"])
    with tempfile.TemporaryDirectory() as work:
        source, output = Path(work)/"room.glb", Path(work)/"panorama.jpg"
        source.write_bytes(raw)
        script = Path(__file__).with_name("render.py")
        subprocess.run(["blender", "-b", "--disable-autoexec", "--python-exit-code", "1",
                        "-P", str(script), "--", str(source), str(output)], cwd=work, check=True, timeout=300)
        return {"photo": base64.b64encode(output.read_bytes()).decode("ascii")}


runpod.serverless.start({"handler": handler})
