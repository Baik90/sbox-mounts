using System.Text;

namespace IdTech3.jedi;

public sealed partial class JediAcademyMount
{
	private Dictionary<string, JediSoundSet> mapSoundSets;
	public IReadOnlyDictionary<string, JediSoundSet> MapSoundSets
	{
		get
		{
			lock ( gate )
				return mapSoundSets ??= JediSoundSets.Parse( Encoding.UTF8.GetString( ReadFile( "sound/sound.txt" ) ?? Array.Empty<byte>() ) );
		}
	}
	public string ResolveMapSound( string name )
	{
		lock ( gate )
		{
			name = Normalize( name );
			if ( string.IsNullOrWhiteSpace( name ) || name.StartsWith( '*' ) || fileSystem == null || string.Equals( System.IO.Path.GetFileNameWithoutExtension( name ), "null", StringComparison.OrdinalIgnoreCase ) )
				return null;
			if ( fileSystem.Exists( name ) )
				return name;
			string stem = System.IO.Path.ChangeExtension( name, null );
			return new[] { stem + ".wav", stem + ".mp3" }.FirstOrDefault( fileSystem.Exists );
		}
	}
}
