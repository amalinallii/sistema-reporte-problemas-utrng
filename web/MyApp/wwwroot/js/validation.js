// Validacion de campos del lado del navegador. Las reglas y los mensajes
// viven aqui; C# solo envia el tipo, el valor y las opciones del campo.

const messages = {
  required: (label) => `Se requiere ${label.toLowerCase()}.`,
  minLength: (label, min) => `${label} debe tener al menos ${min} caracteres.`,
  maxLength: (label, max) => `${label} no debe superar los ${max} caracteres.`,
  email: (label) => `Escribe un correo válido en ${label}.`,
  phone: (label) => `Escribe un teléfono válido en ${label}.`,
  number: (label) => `${label} debe ser un número válido.`,
  min: (label, min) => `${label} debe ser mayor o igual a ${min}.`,
  max: (label, max) => `${label} debe ser menor o igual a ${max}.`,
  pattern: (label) => `${label} tiene un formato inválido.`,
  fileType: (label) => `${label} debe ser una imagen JPG, PNG o WEBP.`,
  fileSize: (label, maxMb) => `${label} no debe superar ${maxMb} MB.`,
  coordinates: (label) => `${label} no es válida.`,
  latitude: (label, min, max) => `${label}: la latitud debe estar entre ${min} y ${max}.`,
  longitude: (label, min, max) => `${label}: la longitud debe estar entre ${min} y ${max}.`,
};

const imageTypes = ['image/jpeg', 'image/png', 'image/webp'];

export function validateField({ type = 'text', value = '', label = 'El campo', rules = {} }) {
  const text = String(value ?? '').trim();

  if (rules.required && text.length === 0) {
    return messages.required(label);
  }

  if (text.length === 0) {
    return null;
  }

  switch (type) {
    case 'email':
      if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(text)) {
        return messages.email(label);
      }
      break;

    case 'tel':
      if (!/^[0-9+()\s.-]{7,20}$/.test(text)) {
        return messages.phone(label);
      }
      break;

    case 'number': {
      const number = Number(text);

      if (!Number.isFinite(number)) {
        return messages.number(label);
      }

      if (rules.min !== null && rules.min !== undefined && number < rules.min) {
        return messages.min(label, rules.min);
      }

      if (rules.max !== null && rules.max !== undefined && number > rules.max) {
        return messages.max(label, rules.max);
      }

      break;
    }
  }

  if (rules.minLength !== null && rules.minLength !== undefined && text.length < rules.minLength) {
    return messages.minLength(label, rules.minLength);
  }

  if (rules.maxLength !== null && rules.maxLength !== undefined && text.length > rules.maxLength) {
    return messages.maxLength(label, rules.maxLength);
  }

  if (rules.pattern) {
    try {
      if (!new RegExp(rules.pattern).test(text)) {
        return messages.pattern(label);
      }
    } catch {
      return messages.pattern(label);
    }
  }

  return null;
}

export function validateFile(elementId, { label = 'El archivo', required = false, maxBytes = null, accept = null } = {}) {
  const input = document.getElementById(elementId);
  const file = input?.files?.[0];

  if (!file) {
    return required ? messages.required(label) : null;
  }

  const accepted = Array.isArray(accept)
    ? accept
    : (accept ? String(accept).split(',').map((type) => type.trim()) : imageTypes);

  const isAccepted = accepted.some((type) =>
    type === file.type || (type.endsWith('/*') && file.type.startsWith(type.slice(0, -1))));

  if (!isAccepted) {
    return messages.fileType(label);
  }

  if (maxBytes !== null && maxBytes !== undefined && file.size > maxBytes) {
    const maxMb = Math.round((maxBytes / (1024 * 1024)) * 10) / 10;
    return messages.fileSize(label, maxMb);
  }

  return null;
}

export function validateCoordinates(latitude, longitude, { label = 'La ubicación' } = {}) {
  if (latitude === null || latitude === undefined || latitude === ''
      || longitude === null || longitude === undefined || longitude === '') {
    return messages.required(label);
  }

  const lat = Number(latitude);
  const lng = Number(longitude);

  if (!Number.isFinite(lat) || !Number.isFinite(lng)) {
    return messages.coordinates(label);
  }

  if (lat < -90 || lat > 90) {
    return messages.latitude(label, -90, 90);
  }

  if (lng < -180 || lng > 180) {
    return messages.longitude(label, -180, 180);
  }

  return null;
}
