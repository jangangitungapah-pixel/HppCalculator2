namespace DonutCalculatorApp.Client.Features.POS.State;

public sealed class PosState
{
    public int CartItemCount { get; private set; }

    public void SetCartItemCount(int cartItemCount)
    {
        CartItemCount = Math.Max(0, cartItemCount);
    }
}
