import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function hasFieldError(control: AbstractControl | null | undefined): boolean {
  return !!control && control.invalid && (control.dirty || control.touched);
}

export function getFieldErrors(control: AbstractControl | null | undefined, messages: Record<string, string>): string[] {
  if (!hasFieldError(control) || !control?.errors) {
    return [];
  }

  return Object.keys(control.errors)
    .map((key) => messages[key])
    .filter((message): message is string => !!message);
}

export function nonNegativeNumberValidator(messageKey = 'nonNegative'): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = Number(control.value);
    return Number.isNaN(value) || value >= 0 ? null : { [messageKey]: true };
  };
}

export function uppercaseValidator(messageKey = 'uppercase'): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = `${control.value ?? ''}`;
    return !value || /[A-Z]/.test(value) ? null : { [messageKey]: true };
  };
}

export function lowercaseValidator(messageKey = 'lowercase'): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = `${control.value ?? ''}`;
    return !value || /[a-z]/.test(value) ? null : { [messageKey]: true };
  };
}

export function digitValidator(messageKey = 'digit'): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = `${control.value ?? ''}`;
    return !value || /\d/.test(value) ? null : { [messageKey]: true };
  };
}

export function specialCharacterValidator(messageKey = 'specialCharacter'): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = `${control.value ?? ''}`;
    return !value || /[^A-Za-z0-9]/.test(value) ? null : { [messageKey]: true };
  };
}
