using SQLite;
using LowEndRig.Models; 

namespace LowEndRig.Services;

public class RigDatabase
{
    private SQLiteAsyncConnection? _db;

    private async Task<SQLiteAsyncConnection> Init()
    {
        if (_db is not null)
            return _db;

        string sciezka = Path.Combine(FileSystem.AppDataDirectory, "rigs_nowa.db3");
        _db = new SQLiteAsyncConnection(sciezka);

        await _db.CreateTableAsync<SongRig>();

        if (await _db.Table<SongRig>().CountAsync() == 0 )
        {
            var domyslneRigs = new List<SongRig>
            {
                new SongRig { Title = "Killing in the Name", Tuning = "Drop D", Bpm = 89, AmpGain = 7.0, AmpBass = 8.0, AmpMid = 5.5, AmpTreble = 7.5, IsDropTuning = true, LastPracticed = new DateTime(2026, 10, 12) },
                new SongRig { Title = "Hysteria", Tuning = "Standard E", Bpm = 94, AmpGain = 9.0, AmpBass = 6.0, AmpMid = 8.0, AmpTreble = 6.0, IsDropTuning = false, LastPracticed = new DateTime(2026, 10, 15) },
                new SongRig { Title = "Bring Me to Life", Tuning = "Standard E", Bpm = 95, AmpGain = 7.5, AmpBass = 7.5, AmpMid = 5.0, AmpTreble = 6.5, IsDropTuning = false, LastPracticed = new DateTime(2026, 10, 18) },
                new SongRig { Title = "Supermassive Black Hole", Tuning = "Standard E", Bpm = 120, AmpGain = 8.5, AmpBass = 7.0, AmpMid = 7.0, AmpTreble = 6.0, IsDropTuning = false, LastPracticed = new DateTime(2026, 10, 20) },
                new SongRig { Title = "Creep", Tuning = "Standard E", Bpm = 92, AmpGain = 4.0, AmpBass = 8.0, AmpMid = 5.0, AmpTreble = 5.0, IsDropTuning = false, LastPracticed = new DateTime(2026, 10, 25) }
            };
            await _db.InsertAllAsync(domyslneRigs);
        }
        return _db;
    }
    public async Task<List<SongRig>> PobierzWszystkieAsync()
    {
        var db = await Init();
        return await db.Table<SongRig>().ToListAsync();
    }
    public async Task ZapiszAsync(SongRig rig)
    {
        var db = await Init();
        if (rig.Id == 0)
            await db.InsertAsync(rig);
        else
            await db.UpdateAsync(rig);
    }
    public async Task UsunAsync(SongRig rig)
    {
        var db = await Init();
        await db.DeleteAsync(rig);
    }
}