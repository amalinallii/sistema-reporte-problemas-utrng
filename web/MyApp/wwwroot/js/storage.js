// Acceso a localStorage. Es el unico punto de la aplicacion que toca la API
// del navegador; el resto del codigo habla con LocalStorageService.
//
// Notas:
// - localStorage es sincrono en JS, pero se expone de forma asincrona porque
//   la interoperabilidad de Blazor siempre lo es.
// - Solo se guardan cadenas. La serializacion (por ejemplo JSON) la hace C#.

// Devuelve el objeto localStorage, o lanza si el navegador lo bloquea
// (modo privado, cookies deshabilitadas, iframes restringidos...).
function storageOrThrow() {
  try {
    const storage = window.localStorage;
    if (!storage) {
      throw new Error('el navegador no expone localStorage');
    }
    return storage;
  } catch (error) {
    throw new Error(`localStorage no esta disponible: ${error?.message ?? error}`);
  }
}

// Lee una clave. Devuelve null si no existe.
export function getItem(key) {
  return storageOrThrow().getItem(key);
}

// Guarda una clave. Lanza si se excede la cuota del origen.
export function setItem(key, value) {
  const storage = storageOrThrow();
  try {
    storage.setItem(key, value);
  } catch (error) {
    throw new Error(`No se pudo guardar '${key}' en localStorage: ${error?.message ?? error}`);
  }
}

// Elimina una clave. No falla si no existia.
export function removeItem(key) {
  storageOrThrow().removeItem(key);
}

// Indica si la clave existe (aunque su valor sea una cadena vacia).
export function hasItem(key) {
  return storageOrThrow().getItem(key) !== null;
}

// Devuelve todas las claves guardadas para este origen.
export function keys() {
  const storage = storageOrThrow();
  const result = [];
  for (let index = 0; index < storage.length; index += 1) {
    result.push(storage.key(index));
  }
  return result;
}

// Borra todas las claves del origen. Usar con cuidado.
export function clear() {
  storageOrThrow().clear();
}
