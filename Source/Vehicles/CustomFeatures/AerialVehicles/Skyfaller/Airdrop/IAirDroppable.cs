using JetBrains.Annotations;
using Verse;

namespace Vehicles;

[PublicAPI]
public interface IAirDroppable : IExposable
{
	Thing Thing { get; }

	ThingDef SkyfallerDef { get; }
}