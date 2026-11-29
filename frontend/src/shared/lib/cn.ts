type ClassValue = (string | undefined | false)[];

export function cn(...classes: ClassValue): string {
  return classes.filter(value => Boolean(value)).join(' ');
}
