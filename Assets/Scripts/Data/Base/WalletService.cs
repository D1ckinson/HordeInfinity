using System;
using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.Data.Base
{
    public class WalletService : IWalletService
    {
        private readonly Wallet _wallet;

        public WalletService(Wallet wallet)
        {
            _wallet = wallet.ThrowIfNull();
        }

        public event Action<int> ValueChanged;

        public int CoinsQuantity => _wallet.Value;

        public void Add(int value)
        {
            _wallet.Value += value.ThrowIfNegative();
            ValueChanged?.Invoke(_wallet.Value);
        }

        public void Spend(int value)
        {
            _wallet.Value -= value.ThrowIfNegative()
                .ThrowIfMoreThan(_wallet.Value);

            ValueChanged?.Invoke(CoinsQuantity);
        }
    }
}
