let stream = null;

// Exige un contexto seguro: en http:// solo funciona en localhost.
export async function startCamera(videoId) {
  stopCamera();

  if (!navigator.mediaDevices?.getUserMedia) {
    return 'Este navegador no expone getUserMedia. Usa https o localhost.';
  }

  const video = document.getElementById(videoId);

  if (!video) {
    return `No se encuentra el contenedor '${videoId}'.`;
  }

  try {
    stream = await navigator.mediaDevices.getUserMedia({
      video: { facingMode: 'user' },
      audio: false,
    });

    video.srcObject = stream;

    // play() puede rechazar por autoplay o por un stream ya terminado.
    await video.play();
  } catch (error) {
    stopCamera();
    return describe(error);
  }

  return null;
}

export function stopCamera() {
  if (!stream) {
    return;
  }

  for (const track of stream.getTracks()) {
    track.stop();
  }

  stream = null;
}

export function captureFrame(videoId) {
  const video = document.getElementById(videoId);

  if (!video || !video.videoWidth) {
    return null;
  }

  const canvas = document.createElement('canvas');
  canvas.width = video.videoWidth;
  canvas.height = video.videoHeight;
  canvas.getContext('2d').drawImage(video, 0, 0);

  return canvas.toDataURL('image/png');
}

function describe(error) {
  switch (error?.name) {
    case 'NotAllowedError':
    case 'SecurityError':
      return 'Permiso de cámara denegado.';
    case 'NotFoundError':
      return 'No se encontró ninguna cámara disponible.';
    case 'NotReadableError':
      return 'La cámara ya está en uso por otra aplicación.';
    default:
      return error?.message ?? 'Error desconocido al abrir la cámara.';
  }
}
