namespace Ryujinx.Horizon.Sdk.Am.Types
{
    public interface IUIHandler
    {
        /// <summary>
        /// Tell the UI that we need to transition to another program.
        /// </summary>
        /// <param name="kind">The program kind.</param>
        /// <param name="value">The value associated to the <paramref name="kind"/>.</param>
        void ExecuteProgram(ProgramSpecifyKind kind, ulong value);

        /// <summary>
        /// Takes a screenshot from the current renderer and saves it in the screenshots folder.
        /// </summary>
        void TakeScreenshot();
    }
}
