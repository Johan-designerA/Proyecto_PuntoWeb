import { HttpErrorResponse } from '@angular/common/http';

import { ProblemDetails } from '../models/api.models';

export function extractApiErrors(error: unknown): string[] {
  if (!(error instanceof HttpErrorResponse)) {
    return ['Ocurrio un error inesperado.'];
  }

  const payload = error.error as ProblemDetails | string | null;

  if (typeof payload === 'string' && payload.trim()) {
    return [payload];
  }

  if (payload && typeof payload === 'object') {
    const errors = payload.errors;

    if (Array.isArray(errors)) {
      const validationMessages = errors
        .map((item) => item?.message?.trim())
        .filter((value): value is string => !!value);

      if (validationMessages.length > 0) {
        return validationMessages;
      }
    }

    if (errors && !Array.isArray(errors)) {
      const validationMessages = Object.values(errors).flat();
      if (validationMessages.length > 0) {
        return validationMessages;
      }
    }

    const messages = [payload.message, payload.title, payload.detail].filter(
      (value): value is string => !!value && value.trim().length > 0,
    );

    if (messages.length > 0) {
      return messages;
    }
  }

  if (error.status === 0) {
    return ['No se pudo conectar con el servidor.'];
  }

  if (error.status === 401) {
    return ['Credenciales incorrectas.'];
  }

  if (error.status === 403) {
    return ['Usuario bloqueado, contacte al administrador.'];
  }

  return ['No fue posible completar la solicitud.'];
}
