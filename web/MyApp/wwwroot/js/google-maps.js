// Conexión con la Google Maps JavaScript API.
// La API key viaja al bundle de Blazor WASM: restrínjala por referrer HTTP en
// Google Cloud, porque no puede tratarse como un secreto.

let loaderPromise = null;
const maps = new Map();

function loadApi(key) {
  if (window.google?.maps) {
    return Promise.resolve(window.google.maps);
  }

  if (loaderPromise) {
    return loaderPromise;
  }

  loaderPromise = new Promise((resolve, reject) => {
    const callback = '__notesMapsReady';

    // Red de seguridad: si la biblioteca no invoca el callback a tiempo,
    // no quedamos colgados esperando window.google.
    const waitForApi = () => {
      const attemptsLeft = 100;
      let attempts = 0;

      const poll = () => {
        if (window.google?.maps) {
          resolve(window.google.maps);
        } else if (++attempts >= attemptsLeft) {
          loaderPromise = null;
          reject(new Error('Google Maps se cargo pero no expuso window.google.maps.'));
        } else {
          setTimeout(poll, 20);
        }
      };

      poll();
    };

    window[callback] = () => {
      delete window[callback];
      waitForApi();
    };

    const script = document.createElement('script');
    script.src = 'https://maps.googleapis.com/maps/api/js'
      + `?key=${encodeURIComponent(key)}&callback=${callback}&v=weekly`;
    script.async = true;
    // Red de seguridad: si la librería no invoca el callback, no quedamos colgados.
    script.onload = () => {
      window[callback]?.();
    };
    script.onerror = () => {
      delete window[callback];
      loaderPromise = null;
      reject(new Error('No se pudo cargar Google Maps JavaScript API.'));
    };
    document.head.appendChild(script);
  });

  return loaderPromise;
}

export async function initMap(containerId, key, latitude, longitude, zoom) {
  const api = await loadApi(key);
  const container = document.getElementById(containerId);

  if (!container) {
    throw new Error(`No se encuentra el contenedor '${containerId}'.`);
  }

  const existing = maps.get(containerId);

  if (existing) {
    existing.map.setCenter({ lat: latitude, lng: longitude });
    existing.map.setZoom(zoom);
    return;
  }

  const map = new api.Map(container, {
    center: { lat: latitude, lng: longitude },
    zoom,
    streetViewControl: false,
    fullscreenControl: true
  });

  maps.set(containerId, { api, map });
}

export function panTo(containerId, latitude, longitude) {
  maps.get(containerId)?.map.panTo({ lat: latitude, lng: longitude });
}

export function disposeMap(containerId) {
  maps.delete(containerId);
}
