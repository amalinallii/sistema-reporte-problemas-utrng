let cached = null;

// El navegador no siempre tiene una posición útil (PC sin GPS, red bloqueada),
// así que la primera lectura puede fallar y el llamador decide qué hacer.
export function getCurrentPositionOnce(dotNetRef) {
  if (cached) {
    publish(dotNetRef, cached);
    return Promise.resolve(null);
  }

  return new Promise((resolve) => {
    navigator.geolocation.getCurrentPosition(
      (position) => {
        cached = {
          latitude: position.coords.latitude,
          longitude: position.coords.longitude,
          accuracy: position.coords.accuracy,
        };

        publish(dotNetRef, cached);
        resolve(null);
      },
      (error) => resolve(describe(error)),
      { enableHighAccuracy: true, timeout: 10000, maximumAge: 0 }
    );
  });
}

export function clearCachedPosition() {
  cached = null;
}

function publish(dotNetRef, position) {
  dotNetRef.invokeMethodAsync(
    'SetPosition',
    position.latitude,
    position.longitude,
    position.accuracy);
}

function describe(error) {
  switch (error.code) {
    case error.PERMISSION_DENIED:
      return 'Permiso de ubicación denegado.';
    case error.POSITION_UNAVAILABLE:
      return 'No se pudo determinar la posición.';
    case error.TIMEOUT:
      return 'La solicitud de ubicación tardó demasiado.';
    default:
      return error.message || 'Error desconocido al leer la ubicación.';
  }
}
