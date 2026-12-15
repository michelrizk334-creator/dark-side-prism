# Dark Side Prism

A rotating 3D ASCII prism inspired by Pink Floyd's *The Dark Side of the Moon*. A white beam enters the glass and a rainbow emerges. Light paths are artistic, not a physics simulation.

[Open the animation](https://michelrizk334-creator.github.io/dark-side-prism/) (after Pages is enabled).

## Usage

Open the link; the animation begins automatically unless reduced motion is enabled. Tap the canvas to pause or resume. Use FULLSCREEN where supported. Compatible browsers can install the PWA; the service worker caches files after a successful online load.

## Deployment

In Settings → Pages, select Deploy from a branch, choose `main` and `/ (root)`, and save. No backend or build step is required.

## Local development

Run `python -m http.server 8000` from the repository root and visit `http://localhost:8000`. Opening index.html directly also previews the animation, but service workers require localhost or HTTPS.
