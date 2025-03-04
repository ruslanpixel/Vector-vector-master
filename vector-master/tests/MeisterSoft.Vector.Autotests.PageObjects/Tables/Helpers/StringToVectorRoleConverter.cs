using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using System;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tables.Helpers
{
    public static class StringToVectorRoleConverter
    {
        private const string adminRoleName = "Администратор";
        private const string economistRoleName = "Экономист";
        private const string prodRoleName = "ГИП";
        private const string directorRoleName = "Директор";
        private const string teamleaderRoleName = "Руководитель подразделения";
        private const string employeeRoleName = "Пользователь";
        private const string hrRoleName = "Кадровый специалист";

        public static VectorRole Convert(string stringToConvert)
        {
            switch (stringToConvert)
            {
                case adminRoleName:
                    return VectorRole.Admin;
                case economistRoleName:
                    return VectorRole.Economist;
                case prodRoleName:
                    return VectorRole.Prod;
                case directorRoleName:
                    return VectorRole.Director;
                case teamleaderRoleName:
                    return VectorRole.TeamLeader;
                case employeeRoleName:
                    return VectorRole.Employee;
                case hrRoleName:
                    return VectorRole.HR;
                default:
                    throw new Exception($"Could not convert '{stringToConvert}' to VectorRole");
            }
        }
    }
}
