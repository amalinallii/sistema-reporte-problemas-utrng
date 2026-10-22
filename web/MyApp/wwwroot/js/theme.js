// Modo claro/oscuro. Es el unico punto que toca el atributo data-bs-theme del
// documento, que es el que lee Bootstrap 5.3 para elegir su tema. La paleta
// propia (los tokens de color) no vive aqui, sino en css/tokens.css.
//
// El resto del codigo habla con ThemeService.

const STORAGE_KEY = 'theme';

// Preferencia del sistema operativo. Se usa solo si el usuario no ha elegido.
export function prefersDark() {
  return typeof window.matchMedia === 'function'
    && window.matchMedia('(prefers-color-scheme: dark)').matches;
}

// Devuelve el tema guardado ('dark' o 'light'). Si no hay nada guardado,
// cae en la preferencia del sistema. Nunca lanza.
export function readTheme() {
  try {
    const stored = window.localStorage.getItem(STORAGE_KEY);
    if (stored === 'dark' || stored === 'light') {
      return stored;
    }
  } catch (error) {
    // localStorage no disponible: se decide con la preferencia del sistema.
  }

  return prefersDark() ? 'dark' : 'light';
}

// Aplica el tema al documento. Devuelve el valor normalizado que quedo activo.
export function applyTheme(theme) {
  const value = theme === 'dark' ? 'dark' : 'light';
  document.documentElement.setAttribute('data-bs-theme', value);
  return value;
}

// Persiste la eleccion del usuario. Si falla, el tema sigue vigente en la
// sesion; solo se pierde al recargar.
export function saveTheme(theme) {
  try {
    window.localStorage.setItem(STORAGE_KEY, theme === 'dark' ? 'dark' : 'light');
  } catch (error) {
    // Sin persistencia.
  }
}
