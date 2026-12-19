# Hosted 360° room photos

The builder exports the selected Automatic layout as one gzip-compressed, self-contained GLB with its camera. The API submits that scene to a private Runpod queue endpoint and polls the same job. The worker renders a 4096 × 2048 equirectangular JPEG using Blender Cycles, OptiX and 16 samples. The API adjusts bright interiors and cuts the gallery cover from the final panorama. Saved angles and rotation cost no additional GPU calls.

## Lighting and materials

The browser removes painted shadow overlays and marks the floor, stone finishes, painted walls, windows and switched-on pendants in glTF extras. Blender sizes the light budget to the room, places daylight at the windows, bounces light off the ceiling and uses a diffuse fill for enclosed spaces. Window exposure uses wall reflectance and the selected time of day separately from the daylight power. Framed artwork uses the builder’s print textures. The floor retains the chosen pattern. Stone and plaster receive procedural grain and relief. The app always requests 4096 × 2048.

## Optional photographic detail

For Real Automatic panoramas the builder draws item IDs into the red channel of a square 1024 px PNG at the starting yaw and its opposite, −12° pitch and 100° vertical field of view. Keep these camera values aligned in render-package.ts and GeneratePlanPanorama.cs. Walls, floor, ceiling, windows, uploaded products, artwork interiors and empty space are excluded. Below 1% eligible coverage the builder skips that direction.

Each supplied mask requests one edit from the configured image provider. Both guides come from the original render. Projection checks run independently, so a failed direction retains the base render. The compositor blends accepted edits inside each item boundary, fading near view edges and strong color differences. The take note identifies accepted directions, e.g. “4K + AI (front + reverse)”, or “4K” for the base render.

## Deployment

- Build the supplied Dockerfile in this directory for Linux AMD64 and publish it to your container registry.
- Create a queue-based endpoint with the image, one RTX A4500, zero minimum workers, one maximum worker and a 330-second execution timeout.
- Configure `Runpod:EndpointId` and `Runpod:ApiKey` in the API's secret store. The browser only communicates with DesignApp.
- In the builder choose Automatic, Real and the 360° view. Deselect the ordinary angles for a panorama-only run. Fake mode remains available for free UI checks.
- The worker accepts one embedded GLB under 6 MB compressed and 80 MB expanded. Missing configuration, oversized packages and render failures surface as generation errors.
