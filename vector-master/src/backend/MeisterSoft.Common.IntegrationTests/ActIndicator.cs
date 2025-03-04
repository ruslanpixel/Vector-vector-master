using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Common.IntegrationTests
{
    public sealed class ActIndicator
    {
        private bool isAct = false;

        public bool IsArrange()
        {
            return isAct == false;
        }

        public void ActStarted()
        {
            isAct = true;
        }
    }
}
