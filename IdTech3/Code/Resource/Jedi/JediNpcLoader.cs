namespace IdTech3.jedi;

internal sealed class JediNpcLoader( JediNpcPreset preset ) : ResourceLoader<JediAcademyMount>
{
	private PrefabFile prefab;
	protected override object Load()
	{
		var profiles = JediBotCatalog.Load( Host );
		return prefab = JediNpcPrefabs.BuildPrefab( preset.Template( profiles ), preset.Profile( profiles ), Path, true );
	}
	protected override void Shutdown()
	{
		if ( prefab != null )
			PrefabBuilder.Destroy( prefab );
		prefab = null;
		base.Shutdown();
	}
}
