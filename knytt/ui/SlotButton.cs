using Godot;

public class SlotButton : GDKnyttButton
{
    [Export]
    public int slot = 1;

    [Signal]
    public delegate void StartGame();

    public bool ConfirmActive
    {
        get { return GetNode<TextureRect>("ConfirmArrow").Visible; }
        set { GetNode<TextureRect>("ConfirmArrow").Visible = value; }
    }

    public bool EraseActive
    {
        get { return GetNode<TextureRect>("EraseArrow").Visible; }
        set { GetNode<TextureRect>("EraseArrow").Visible = value; }
    }

    public bool CopyActive
    {
        get { return GetNode<TextureRect>("CopyArrow").Visible; }
        set { GetNode<TextureRect>("CopyArrow").Visible = value; }
    }

    public bool StartLoadActive
    {
        get { return GetNode<TextureRect>("StartLoadArrow").Visible; }
        set
        {
            GetNode<TextureRect>("StartLoadArrow").Visible = value;
            if (value) { GetNode<Button>("StartLoadArrow/StartLoadButton").GrabFocus(); }
        }
    }

    // Dir/filename without slot # or .ini
    string _base_file;
    public string BaseFile
    {
        get { return _base_file; }
        set
        {
            _base_file = value;
            checkSlot();
        }
    }

    public bool NewMode { get; private set; }

    public File SlotFile
    {
        get
        {
            var f = new File();
            f.Open(FullFilename, File.ModeFlags.Read);
            return f;
        }
    }

    public string FullFilename => $"{BaseFile} {slot}.ini"; 
    public byte[] FileToCopy { get; set; }
    public bool IsCurrent { get; set; }

    public override void _Ready()
    {
        Text = $"Slot {slot}";
        close();
    }

    // Check the slot and configure
    public void checkSlot()
    {
        close();
        var f = SlotFile;
        if (f.IsOpen()) { setupLoadMode(); }
        else { setupNewMode(); }
        f.Close();
        GetNode<Control>("GreenLayer").Modulate = IsCurrent ? new Color(0, 0, 0) : new Color(1, 1, 1);
    }

    private void setupNewMode()
    {
        NewMode = true;
        GetNode<Button>("StartLoadArrow/StartLoadButton").Text = "Start New Game";
        GetNode<Control>("GreenLayer").Visible = false;
    }

    private void setupLoadMode()
    {
        NewMode = false;
        GetNode<Button>("StartLoadArrow/StartLoadButton").Text = "Load Game";
        GetNode<Control>("GreenLayer").Visible = true;
    }

    public void close()
    {
        ConfirmActive = false;
        EraseActive = false;
        StartLoadActive = false;
        CopyActive = false;
    }

    public void _on_SlotButton_pressed()
    {
        ClickPlayer.Play();
        GetNode<InfoScreen>("../..").closeOtherSlots(this.slot);
        StartLoadActive = true;
        if (!NewMode) { EraseActive = true; }
        else if (FileToCopy != null) { CopyActive = true; }
    }

    public void _on_EraseButton_pressed()
    {
        ClickPlayer.Play();
        ConfirmActive = true;
    }

    public void _on_ConfirmButton_pressed()
    {
        ClickPlayer.Play();
        var dir = new Directory();
        dir.Remove(FullFilename);
        checkSlot();
        GrabFocus();
    }

    private void _on_CopyButton_pressed()
    {
        ClickPlayer.Play();
        var f = new File();
        f.Open(FullFilename, File.ModeFlags.Write);
        f.StoreBuffer(FileToCopy);
        f.Close();
        EmitSignal(nameof(StartGame), false, FullFilename, slot);
    }

    public void _on_StartLoadButton_pressed()
    {
        ClickPlayer.Play();
        // Message up to the level selection with a new? flag, the filename, and the slot number
        EmitSignal(nameof(StartGame), NewMode, FullFilename, slot);
    }

    public void _on_Button_ShowHint(string h)
    {
        EmitSignal(nameof(ShowHint), h != null ? hint : null);
    }
}
