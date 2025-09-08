using DevTools.Testing;
using Verse;

namespace SmashTools.UnitTesting;

[UnitTest(TestType.MainMenu)]
[TestCategory(TestCategoryNames.Utils)]
[TestDescription("Math utility methods")]
internal class UnitTest_Ext_Math
{
	[Test]
	private void DropAngle()
	{
		const float MinAngle = 160;
		const float MaxAngle = 200;
		const float CenterAngle = MaxAngle - (MaxAngle - MinAngle) / 2;

		// Straight right
		float result = Ext_Math.DropAngle(new IntVec3(0, 0, 0), new IntVec3(1, 0, 0), MinAngle, MaxAngle);
		Expect.AreApproximatelyEqual(result, MinAngle);

		// Straight left
		result = Ext_Math.DropAngle(new IntVec3(1, 0, 0), new IntVec3(0, 0, 0), MinAngle, MaxAngle);
		Expect.AreApproximatelyEqual(result, MaxAngle);

		// Straight up
		result = Ext_Math.DropAngle(new IntVec3(0, 0, 0), new IntVec3(0, 0, 1), MinAngle, MaxAngle);
		Expect.AreApproximatelyEqual(result, CenterAngle);

		// Straight down
		result = Ext_Math.DropAngle(new IntVec3(0, 0, 1), new IntVec3(0, 0, 0), MinAngle, MaxAngle);
		Expect.AreApproximatelyEqual(result, CenterAngle);
	}
}