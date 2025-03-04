export const REGEXP_PATTERNS: { [key: string]: RegExp } = {
  formulaInvalidChar: new RegExp(/[^\sA-Za-z0-9+\-\*|/\^\.\(\)]/),
  email: new RegExp(/^[a-zA-Z0-9.!#$%&’*+/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$/),
  noSpecialsUserName: new RegExp(/^\.?(\w+\.)*\w+\.?$/),
  noSpecials: new RegExp(/[^A-Za-z0-9]/),
  displayName: new RegExp(
    /^(\.?(([\w\p{L}]+\.)|([\w\p{L}]+-))*[\w\p{L}]+\.?\s)*\.?(([\w\p{L}]+\.)|([\w\p{L}]+-))*[\w\p{L}]+\.?$/
  ),
  phoneNumber: new RegExp(/^((\+7|7|8)+([0-9]){10})$/),
  noSpaces: new RegExp(/^[^\s]{1,}$/),
  nonSpacesExistance: new RegExp(/^.*[\S]+.*$/),
  uppercaseLatinCharsExistance: new RegExp(/^.*[A-Z]+.*$/),
  lowercaseLatinCharsExistance: new RegExp(/^.*[a-z]+.*$/),
  numericCharsExistance: new RegExp(/^.*[0-9]+.*$/),
  apiControllerRoute: new RegExp(/(\/api\/)([a-zA-Z0-9-])*/),
  passwordPattern: new RegExp(/^[a-zA-Z0-9.!@#$%&'*+/=?^_`{|}~-]*$/),
  url: new RegExp(
    '^' +
    '(http://www.|https://www.|http://|https://)?' + // protocol
    '[a-z0-9]+([-.]{1}[a-z0-9]+)*' +
    '.' +
    '[a-z]{2,5}' + // 1st level domain
    '(:[0-9]{1,5})?' + // port
    '(/.*)?' + // path
      '$'
  ),
  ip: new RegExp(
    // tslint:disable-next-line: max-line-length
    /(^\s*((([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])\.){3}([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5]))\s*$)|(^\s*((([0-9A-Fa-f]{1,4}:){7}([0-9A-Fa-f]{1,4}|:))|(([0-9A-Fa-f]{1,4}:){6}(:[0-9A-Fa-f]{1,4}|((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3})|:))|(([0-9A-Fa-f]{1,4}:){5}(((:[0-9A-Fa-f]{1,4}){1,2})|:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3})|:))|(([0-9A-Fa-f]{1,4}:){4}(((:[0-9A-Fa-f]{1,4}){1,3})|((:[0-9A-Fa-f]{1,4})?:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:))|(([0-9A-Fa-f]{1,4}:){3}(((:[0-9A-Fa-f]{1,4}){1,4})|((:[0-9A-Fa-f]{1,4}){0,2}:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:))|(([0-9A-Fa-f]{1,4}:){2}(((:[0-9A-Fa-f]{1,4}){1,5})|((:[0-9A-Fa-f]{1,4}){0,3}:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:))|(([0-9A-Fa-f]{1,4}:){1}(((:[0-9A-Fa-f]{1,4}){1,6})|((:[0-9A-Fa-f]{1,4}){0,4}:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:))|(:(((:[0-9A-Fa-f]{1,4}){1,7})|((:[0-9A-Fa-f]{1,4}){0,5}:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:)))(%.+)?\s*$)/
  ),
  port: new RegExp(/^[\d]{0,5}$/),
  uuid: new RegExp(/[0-9a-fA-F]{8}\-[0-9a-fA-F]{4}\-[0-9a-fA-F]{4}\-[0-9a-fA-F]{4}\-[0-9a-fA-F]{12}/),
  onlyNumbers: new RegExp(/^[0-9]{1,}$/, 'gm'),
  onlyLatinChars: new RegExp(/^[A-Za-z]*$/, 'gm'),
  isIOS: new RegExp(/iPad|iPhone|iPod/),
  isAndroid: new RegExp(/android/i),
  isMac: new RegExp(/Mac/),
  isWindows: new RegExp(/Win/),
  isLinux: new RegExp(/Linux/)
};
