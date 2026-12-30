using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Windows.Forms;
using GTA;
using GTA.Math;
using GTA.UI;

// Evidence Locker - ScriptHookVDotNet script
// O = pick up the evidence you are looking at (within 3 metres)
// L = show what is in your bag
// Z = seal the bag into a zip file in the locker folder

public class EvidenceLocker : Script
{
    private readonly List<string> bag = new List<string>();
    private string lockerFolder;
    private string bagFile;
    private Keys pickupKey = Keys.O;
    private Keys viewKey = Keys.L;
    private Keys sealKey = Keys.Z;
    private Keys typeKey = Keys.B; // B = type in what you found from a search
    private float pickupRange = 3.0f;
    private float aimTolerance = 0.92f; // how closely you must look at it (1 = dead centre)

    public EvidenceLocker()
    {
        string root = Path.Combine(Directory.GetCurrentDirectory(), "EvidenceLocker");
        lockerFolder = Path.Combine(root, "Locker");
        bagFile = Path.Combine(root, "CurrentBag.txt");
        Directory.CreateDirectory(lockerFolder);
        if (File.Exists(bagFile)) bag.AddRange(File.ReadAllLines(bagFile));

        Tick += OnTick;
        KeyDown += OnKeyDown;
        Interval = 50;
    }

    private void OnTick(object sender, EventArgs e) { }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == pickupKey) TryPickup();
        else if (e.Key == viewKey) ShowBag();
        else if (e.Key == sealKey) SealBag();
        else if (e.Key == typeKey) TypeIntoBag();
    }

    // Opens a text box so you can type what a search found, e.g. "sunglasses, pills, ticket".
    private void TypeIntoBag()
    {
        string text = Game.GetUserInput("Type what you found", "", 120);
        if (string.IsNullOrWhiteSpace(text)) { Notification.Show("Nothing typed."); return; }

        bag.Add(string.Format("{0} | {1:yyyy-MM-dd HH:mm:ss} | searched: {2}", "Search", DateTime.Now, text.Trim()));
        File.WriteAllLines(bagFile, bag.ToArray());
        Notification.Show("~g~Added to bag: " + text.Trim());
    }

    private void TryPickup()
    {
        Vector3 camPos = GameplayCamera.Position;
        Vector3 camDir = GameplayCamera.Direction;
        Ped player = Game.Player.Character;

        Entity best = null;
        float bestScore = aimTolerance;

        foreach (Prop prop in World.GetNearbyProps(player.Position, pickupRange))
        {
            float score = AimScore(camPos, camDir, prop.Position);
            if (score > bestScore) { bestScore = score; best = prop; }
        }

        if (best == null)
        {
            Notification.Show("~r~Nothing evidence-worthy in your sight.");
            return;
        }

        string name = best.Model.Hash.ToString();
        try { name = ((Prop)best).Model.Hash.ToString(); } catch { }

        bag.Add(string.Format("{0} | {1:yyyy-MM-dd HH:mm:ss} | hash {2}", "Item", DateTime.Now, name));
        File.WriteAllLines(bagFile, bag.ToArray());
        best.Delete();
        Notification.Show("~g~Bagged evidence. Items in bag: " + bag.Count);
    }

    private float AimScore(Vector3 camPos, Vector3 camDir, Vector3 target)
    {
        Vector3 toTarget = (target - camPos);
        if (toTarget.Length() > pickupRange + 1f) return 0f;
        return Vector3.Dot(camDir.Normalized, toTarget.Normalized);
    }

    private void ShowBag()
    {
        if (bag.Count == 0) { Notification.Show("Your bag is empty."); return; }
        Notification.Show("~b~Bag (" + bag.Count + " items):");
        foreach (string line in bag.Skip(Math.Max(0, bag.Count - 10)))
            Notification.Show(line);
    }

    private void SealBag()
    {
        if (bag.Count == 0) { Notification.Show("Nothing to seal."); return; }
        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string zipPath = Path.Combine(lockerFolder, "Bag_" + stamp + ".zip");
        string tempTxt = Path.Combine(lockerFolder, "Bag_" + stamp + ".txt");

        File.WriteAllLines(tempTxt, bag.ToArray());
        using (ZipArchive zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            zip.CreateEntryFromFile(tempTxt, "evidence.txt");
        File.Delete(tempTxt);

        bag.Clear();
        File.WriteAllText(bagFile, string.Empty);
        Notification.Show("~g~Bag sealed to locker: " + Path.GetFileName(zipPath));
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using GTA;
using GTA.Math;
using GTA.UI;

// Evidence Locker - ScriptHookVDotNet script
// O = pick up the evidence you are looking at (within 3 metres)
// L = show what is in your bag
// Z = seal the bag into a zip file in the locker folder

public class EvidenceLocker : Script
{
    private readonly List<string> bag = new List<string>();
    private string lockerFolder;
    private string bagFile;
    private Keys pickupKey = Keys.O;
    private Keys viewKey = Keys.L;
    private Keys sealKey = Keys.Z;
    private Keys typeKey = Keys.B; // B = type in what you found from a search
    private float pickupRange = 3.0f;
    private float aimTolerance = 0.92f; // how closely you must look at it (1 = dead centre)

    public EvidenceLocker()
    {
        string root = Path.Combine(Directory.GetCurrentDirectory(), "EvidenceLocker");
        lockerFolder = Path.Combine(root, "Locker");
        bagFile = Path.Combine(root, "CurrentBag.txt");
        Directory.CreateDirectory(lockerFolder);
        if (File.Exists(bagFile)) bag.AddRange(File.ReadAllLines(bagFile));

        Tick += OnTick;
        KeyDown += OnKeyDown;
        Interval = 50;
    }

    private void OnTick(object sender, EventArgs e) { }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == pickupKey) TryPickup();
        else if (e.Key == viewKey) ShowBag();
        else if (e.Key == sealKey) SealBag();
        else if (e.Key == typeKey) TypeIntoBag();
    }

    // Opens a text box so you can type what a search found, e.g. "sunglasses, pills, ticket".
    private void TypeIntoBag()
    {
        string text = Game.GetUserInput("Type what you found", "", 120);
        if (string.IsNullOrWhiteSpace(text)) { Notification.Show("Nothing typed."); return; }

        bag.Add(string.Format("{0} | {1:yyyy-MM-dd HH:mm:ss} | searched: {2}", "Search", DateTime.Now, text.Trim()));
        File.WriteAllLines(bagFile, bag.ToArray());
        Notification.Show("~g~Added to bag: " + text.Trim());
    }

    private void TryPickup()
    {
        Vector3 camPos = GameplayCamera.Position;
        Vector3 camDir = GameplayCamera.Direction;
        Ped player = Game.Player.Character;

        Entity best = null;
        float bestScore = aimTolerance;

        foreach (Prop prop in World.GetNearbyProps(player.Position, pickupRange))
        {
            float score = AimScore(camPos, camDir, prop.Position);
            if (score > bestScore) { bestScore = score; best = prop; }
        }

        if (best == null)
        {
            Notification.Show("~r~Nothing evidence-worthy in your sight.");
            return;
        }

        string name = best.Model.Hash.ToString();
        try { name = ((Prop)best).Model.Hash.ToString(); } catch { }

        bag.Add(string.Format("{0} | {1:yyyy-MM-dd HH:mm:ss} | hash {2}", "Item", DateTime.Now, name));
        File.WriteAllLines(bagFile, bag.ToArray());
        best.Delete();
        Notification.Show("~g~Bagged evidence. Items in bag: " + bag.Count);
    }

    private float AimScore(Vector3 camPos, Vector3 camDir, Vector3 target)
    {
        Vector3 toTarget = (target - camPos);
        if (toTarget.Length() > pickupRange + 1f) return 0f;
        return Vector3.Dot(camDir.Normalized, toTarget.Normalized);
    }

    private void ShowBag()
    {
        if (bag.Count == 0) { Notification.Show("Your bag is empty."); return; }
        Notification.Show("~b~Bag (" + bag.Count + " items):");
        foreach (string line in bag.Skip(Math.Max(0, bag.Count - 10)))
            Notification.Show(line);
    }

    private void SealBag()
    {
        if (bag.Count == 0) { Notification.Show("Nothing to seal."); return; }
        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string zipPath = Path.Combine(lockerFolder, "Bag_" + stamp + ".zip");
        string tempTxt = Path.Combine(lockerFolder, "Bag_" + stamp + ".txt");

        File.WriteAllLines(tempTxt, bag.ToArray());
        using (ZipArchive zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            zip.CreateEntryFromFile(tempTxt, "evidence.txt");
        File.Delete(tempTxt);

        bag.Clear();
        File.WriteAllText(bagFile, string.Empty);
        Notification.Show("~g~Bag sealed to locker: " + Path.GetFileName(zipPath));
    }
}
