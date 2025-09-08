using System.Collections.Generic;
using RimWorld;
using SmashTools;
using UnityEngine.Assertions;
using Verse;

namespace Vehicles;

public class DropShip : IExposable
{
	private const float DropAngleRange = 15;
	private static readonly FloatRange ExtraAngleVariance = new(-5, 5);

	private static readonly List<Pawn> UnspawnedParatroopers = [];

	private Map map;
	private Faction faction;
	private SoundDef flyoverSoundDef;

	private Properties properties;
	private DropZone dropZone;
	private List<IAirDroppable> airDroppables = [];

	public DropShip(Map map, DropZone dropZone, in Properties properties)
	{
		this.map = map;
		this.dropZone = dropZone;
		this.properties = properties;
	}

	private float DropAngle { get; set; }

	public Faction Faction
	{
		get => faction;
		init => faction = value;
	}

	public SoundDef FlyoverSoundDef
	{
		get => flyoverSoundDef;
		init => flyoverSoundDef = value;
	}

	public void Add(IAirDroppable airDroppable)
	{
		airDroppables.Add(airDroppable);
	}

	private void RecalculateDropAngle()
	{
		const float DownAngle = 180;
		const float DropAngleMin = DownAngle - DropAngleRange;
		const float DropAngleMax = DownAngle + DropAngleRange;

		DropAngle = Ext_Math.DropAngle(dropZone.from, dropZone.to, DropAngleMin, DropAngleMax);
	}

	public void Tick()
	{
		if (properties.lifetime-- <= 0)
		{
			DropAll();
			Destroy();
		}

		if (properties.delayDropByTicks-- > 0)
			return;

		if (properties.ticksToNextDrop-- <= 0)
		{
			TryDropSingle();
			properties.ticksToNextDrop = properties.ticksBetweenDrops;
		}
	}

	private void TryDropSingle()
	{
		if (airDroppables.Count == 0)
			return;

		int index = dropZone.dropPoints.Count - airDroppables.Count;
		IAirDroppable airDroppable = airDroppables.Pop();
		IntVec3 dropSpot = dropZone.dropPoints[index];
		TryDropNear(airDroppable, map, dropSpot, DropAngle);
	}

	private void DropAll()
	{
		while (airDroppables.Count > 0)
		{
			TryDropSingle();
		}
	}

	private void Destroy()
	{
		map.GetCachedMapComponent<AirdropManager>().Remove(this);
	}

	private void ReleaseAirdrop()
	{
		//using ClearOnDispose<Pawn> cod = new(UnspawnedParatroopers);
		//for (int i = 0; i < airDroppables.Count; i++)
		//{
		//	IAirDroppable droppable = airDroppables[i];
		//	IntVec3 dropSpot = dropZone.dropPoints[i];
		//	if (!TryDropNear(droppable, map, dropSpot, DropAngle))
		//	{
		//		UnspawnedParatroopers.Add(pawn);
		//	}
		//}

		//if (UnspawnedParatroopers.Count > 0)
		//{
		//	const int TimeToEnter = 4 * 1000; // ms

		//	Log.Warning($"Unable to spawn {UnspawnedParatroopers.Count} paratroopers. Entering from edge...");
		//	List<Pawn> pawnsToEnterEdge = UnspawnedParatroopers.ToList();
		//	new Debouncer(delegate
		//	{
		//		IntVec3 edgeWalkIn = dropZone.dropPoints[0];
		//		foreach (Pawn pawn in pawnsToEnterEdge)
		//		{
		//			IntVec3 loc = CellFinder.RandomClosewalkCellNear(edgeWalkIn, map, 12);
		//			GenSpawn.Spawn(pawn, loc, map, Rot4.Random);
		//		}
		//	}, TimeToEnter).Invoke();
		//}
	}

	void IExposable.ExposeData()
	{
		Scribe_References.Look(ref map, nameof(map));
		Scribe_References.Look(ref faction, nameof(faction));
		Scribe_Defs.Look(ref flyoverSoundDef, nameof(flyoverSoundDef));

		Scribe_Deep.Look(ref properties, nameof(properties));
		Scribe_Deep.Look(ref dropZone, nameof(dropZone));
		Scribe_Collections.Look(ref airDroppables, nameof(airDroppables), LookMode.Deep);

		if (Scribe.mode == LoadSaveMode.PostLoadInit)
		{
			RecalculateDropAngle();
		}
	}

	private static bool TryDropNear(IAirDroppable airDroppable, Map map, IntVec3 dropCenter, float angle)
	{
		//bool roofPunch = faction != null && faction.HostileTo(Faction.OfPlayer);
		if (!DropCellFinder.TryFindDropSpotNear(dropCenter, map, out IntVec3 position,
			allowFogged: false, canRoofPunch: true,
			allowIndoors: true, maxRadius: 9,
			mustBeReachableFromCenter: false))
		{
			return false;
		}

		Skyfaller skyfaller = AirdropSkyfallerMaker.MakeAirdrop(airDroppable, angle + ExtraAngleVariance.RandomInRange);
		GenSpawn.Spawn(skyfaller, position, map);
		return true;
	}

	public record Properties : IExposable
	{
		public required int lifetime;
		public int ticksBetweenDrops = int.MaxValue;
		public int delayDropByTicks;

		public int ticksToNextDrop;

		void IExposable.ExposeData()
		{
			Scribe_Values.Look(ref lifetime, nameof(lifetime));
			Scribe_Values.Look(ref ticksBetweenDrops, nameof(ticksBetweenDrops));
			Scribe_Values.Look(ref delayDropByTicks, nameof(delayDropByTicks));
			Scribe_Values.Look(ref ticksToNextDrop, nameof(ticksToNextDrop));
		}
	}
}