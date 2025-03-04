export function isEquivalent<T>(obj1: T, obj2: T): boolean {
  if (obj1 === obj2) {
    return true;
  }

  if (!(obj1 instanceof Object) || !(obj2 instanceof Object)) {
    return false;
  }

  if (obj1.constructor !== obj2.constructor) {
    return false;
  }

  for (const property in obj1) {
    if (!obj1.hasOwnProperty(property)) {
      continue;
    }
    if (!obj2.hasOwnProperty(property)) {
      return false;
    }
    if (obj1[property] === obj2[property]) {
      continue;
    }
    if (typeof obj1[property] !== 'object') {
      return false;
    }
    if (!isEquivalent(obj1[property], obj2[property])) {
      return false;
    }
  }
  for (const property in obj2) {
    if (obj2.hasOwnProperty(property) && !obj1.hasOwnProperty(property)) {
      return false;
    }
  }
  return true;
}
