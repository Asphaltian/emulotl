namespace Emulotl.RetroAchievements;

public struct ConditionState
{
	public TypedValue MeasuredValue;
	public bool IsMeasuredFromHits;
	public bool CanMeasure;
	public int AddedHits;
	public bool IsTrue;
	public bool IsPrimed;
	public bool IsPaused;
	public bool AndNext;
	public bool OrNext;
	public bool ResetNext;

	public bool HasHits;
	public bool WasReset;
	public bool WasHitReset;

	public void Begin()
	{
		MeasuredValue = default;
		IsMeasuredFromHits = false;
		CanMeasure = true;
		AddedHits = 0;
		IsTrue = true;
		IsPrimed = true;
		IsPaused = false;
		AndNext = true;
		OrNext = false;
		ResetNext = false;
	}
}
