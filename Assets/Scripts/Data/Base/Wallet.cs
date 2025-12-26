using System;

namespace Assets.Scripts.Data.Base
{
    [Serializable]
    public class Wallet
    {
        public int Value;

        public Wallet()
        {
            Value = 20;
        }
    }
}
