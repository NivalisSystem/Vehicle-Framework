using Verse;

namespace Vehicles;

public class Paratrooper : IAirDroppable
{
	public Pawn pawn;

	Thing IAirDroppable.Thing => pawn;

	ThingDef IAirDroppable.SkyfallerDef => SkyfallerDefOf.AirdropParatrooper;

	public Paratrooper(Pawn pawn)
	{
		this.pawn = pawn;
	}

	void IExposable.ExposeData()
	{
		Scribe_Deep.Look(ref pawn, nameof(pawn));
	}
}