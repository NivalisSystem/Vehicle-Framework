using System.Collections.Generic;
using JetBrains.Annotations;
using Verse;

namespace Vehicles;

[PublicAPI]
public class AirdropSupplies : IAirDroppable
{
	private Airdrop airdrop = (Airdrop)ThingMaker.MakeThing(ThingDefOf_Vehicles.Airdrop);

	Thing IAirDroppable.Thing => airdrop;

	ThingDef IAirDroppable.SkyfallerDef => SkyfallerDefOf.AirdropPackage;

	public AirdropSupplies()
	{
	}

	public AirdropSupplies(IEnumerable<Thing> things)
	{
		foreach (Thing thing in things)
		{
			Pack(thing);
		}
	}

	public void Pack(Thing thing)
	{
		airdrop.innerContainer.TryAddOrTransfer(thing);
	}

	void IExposable.ExposeData()
	{
		Scribe_Deep.Look(ref airdrop, nameof(airdrop));
	}
}