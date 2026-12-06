namespace MonoSandbox;

/// <summary>
/// Controller input read from the game's own poller (replaces the GorillaLibrary InputUtility dependency).
/// </summary>
public static class Inputs
{
	private const float GripThreshold = 0.5f;

	private static ControllerInputPoller Poller => ControllerInputPoller.instance;

	public static bool RightPrimary => Poller != null && Poller.rightControllerPrimaryButton;

	public static bool RightSecondary => Poller != null && Poller.rightControllerSecondaryButton;

	public static float RightTrigger => Poller != null ? Poller.rightControllerIndexFloat : 0f;

	public static float RightGrip => Poller != null ? Poller.rightControllerGripFloat : 0f;

	public static bool LeftGrip => Poller != null && Poller.leftControllerGripFloat > GripThreshold;
}
