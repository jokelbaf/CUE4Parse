using CUE4Parse.UE4.Objects.UObject;

namespace CUE4Parse.UE4.Assets.Exports.FastGeoStreaming;

public class FKuroPrimitiveSceneProxyDesc
{
    public bool[] Flags;
    public EComponentMobility Mobility;
    public int TranslucencySortPriority;
    public FLightingChannels LightingChannels;
    public FName ActorName;
    public FName ComponentName;
    public FName GridName;
    public int VisibilityId;
    public float CachedMaxDrawDistance;
    public float MinDrawDistance;
    public float BoundsScale;
    public bool[] MoreFlags;

    public FKuroPrimitiveSceneProxyDesc(FFastGeoArchive Ar)
    {
        Flags = Ar.ReadArray(40, Ar.ReadBoolean);
        Mobility = Ar.Read<EComponentMobility>();
        TranslucencySortPriority = Ar.Read<int>();
        Ar.Position += 7;
        LightingChannels = new FLightingChannels(Ar);
        Ar.Position += 7;
        ActorName = Ar.ReadFName();
        ComponentName = Ar.ReadFName();
        GridName = Ar.ReadFName();
        VisibilityId = Ar.Read<int>();
        CachedMaxDrawDistance = Ar.Read<float>();
        MinDrawDistance = Ar.Read<float>();
        BoundsScale = Ar.Read<float>();
        Ar.Position += 21;
        MoreFlags = Ar.ReadArray(27, Ar.ReadBoolean);
        Ar.Position += 21;
    }
}
