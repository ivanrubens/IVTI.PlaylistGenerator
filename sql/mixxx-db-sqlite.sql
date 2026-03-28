select * from Playlists p where p.name like '%00 - Freestyle%'

-- query principal
select tl.*
from library l 
	join track_locations tl on (tl.id = l.location )
		join PlaylistTracks pt on (l.id = pt.track_id )
			join Playlists p on (p.id = pt.playlist_id )
and l.id = 31326;


select l.*
from library l join PlaylistTracks pt on (l.id = pt.track_id )
	join Playlists p on (p.id = pt.playlist_id )
	and p.name like '%00 - Freestyle%'
	
select c.*
from crates c ;

select * from Playlists p where hidden != 0;

select * from track_locations tl 