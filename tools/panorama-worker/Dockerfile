FROM linuxserver/blender:4.3.2@sha256:a1e44ce2700ac5e586594e4bbc36dbb3dc8d3f7896e5f45f036a6128f520bdcf
RUN apt-get update && apt-get install -y --no-install-recommends python3-venv && rm -rf /var/lib/apt/lists/* \
    && python3 -m venv /opt/worker && /opt/worker/bin/pip install --no-cache-dir runpod==2.5.0
COPY handler.py render.py /opt/panorama/
ENTRYPOINT ["/opt/worker/bin/python", "-u", "/opt/panorama/handler.py"]
