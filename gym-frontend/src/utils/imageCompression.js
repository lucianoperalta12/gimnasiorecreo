/**
 * Redimensiona y comprime una imagen en el navegador a WebP (con fallback a JPEG).
 * @param {File} file
 * @param {{ maxSize?: number, quality?: number }} options
 * @returns {Promise<File>}
 */
export function compressImage(file, { maxSize = 400, quality = 0.82 } = {}) {
  return new Promise((resolve, reject) => {
    const objectUrl = URL.createObjectURL(file)
    const img = new Image()

    img.onload = () => {
      URL.revokeObjectURL(objectUrl)
      let { width, height } = img
      if (width > maxSize || height > maxSize) {
        if (width >= height) {
          height = Math.round((height * maxSize) / width)
          width = maxSize
        } else {
          width = Math.round((width * maxSize) / height)
          height = maxSize
        }
      }

      const canvas = document.createElement('canvas')
      canvas.width = width
      canvas.height = height
      const ctx = canvas.getContext('2d')
      if (!ctx) {
        reject(new Error('No se pudo procesar la imagen'))
        return
      }
      ctx.drawImage(img, 0, 0, width, height)

      canvas.toBlob(
        (webpBlob) => {
          if (webpBlob && webpBlob.type === 'image/webp') {
            resolve(new File([webpBlob], 'logo.webp', { type: 'image/webp' }))
            return
          }
          canvas.toBlob(
            (jpegBlob) => {
              if (!jpegBlob) {
                reject(new Error('No se pudo comprimir la imagen'))
                return
              }
              resolve(new File([jpegBlob], 'logo.jpg', { type: 'image/jpeg' }))
            },
            'image/jpeg',
            quality
          )
        },
        'image/webp',
        quality
      )
    }

    img.onerror = () => {
      URL.revokeObjectURL(objectUrl)
      reject(new Error('El archivo seleccionado no es una imagen válida'))
    }

    img.src = objectUrl
  })
}
