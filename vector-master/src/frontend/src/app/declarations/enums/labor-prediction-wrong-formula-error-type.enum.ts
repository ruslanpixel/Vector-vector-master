export enum LaborPredictionWrongFormulaErrorType {
  NotSet = 'NotSet',
  InvalidCharacters = 'InvalidCharacters',
  Parse = 'Parse',
  ContainsNotAllEnabledVariableNames = 'ContainsNotAllEnabledVariableNames',
  ContainsNonexistentVariableNames = 'ContainsNonexistentVariableNames',
  CannotCalculate = 'CannotCalculate'
}
