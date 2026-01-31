#!/usr/bin/env fish
# VMF to BSP compiler for TF2 maps (Linux via Wine)
# Usage: ./compile-vmf.fish <mapname.vmf> [fast|full]
#
# Requires:
#   - Wine installed
#   - Source SDK compile tools at ~/.local/share/source-compile-tools/sdk-win/bin/
#   - TF2 installed via Steam
#
# The compile tools can be extracted from Source SDK Base 2013 Singleplayer:
#   Steam Library -> Tools -> Source SDK Base 2013 Singleplayer
#   Copy bin/vbsp.exe, bin/vvis.exe, bin/vrad.exe to the sdk-win/bin folder

set SDK_BIN "$HOME/.local/share/source-compile-tools/sdk-win/bin"
set TF2_DIR "$HOME/.steam/steam/steamapps/common/Team Fortress 2"
set GAME_DIR "$TF2_DIR/tf"

# Check if tools exist
if not test -f "$SDK_BIN/vbsp.exe"
    echo "Error: Compile tools not found at $SDK_BIN"
    echo ""
    echo "To set up compile tools:"
    echo "  1. Install 'Source SDK Base 2013 Singleplayer' from Steam (in Tools)"
    echo "  2. mkdir -p ~/.local/share/source-compile-tools/sdk-win/bin"
    echo "  3. Copy vbsp.exe, vvis.exe, vrad.exe from the SDK's bin folder"
    exit 1
end

# Check arguments
if test (count $argv) -lt 1
    echo "Usage: $0 <mapname.vmf> [fast|full]"
    echo "  fast - Quick compile (fast vis, basic lighting) - good for testing"
    echo "  full - Full compile with vis and HDR lighting (default) - for release"
    exit 1
end

set VMF_PATH $argv[1]
set MODE "full"
if test (count $argv) -ge 2
    set MODE $argv[2]
end

# Get absolute path and map name
set VMF_PATH (realpath "$VMF_PATH")
set MAP_NAME (basename "$VMF_PATH" .vmf)
set MAP_DIR (dirname "$VMF_PATH")

if not test -f "$VMF_PATH"
    echo "Error: File not found: $VMF_PATH"
    exit 1
end

echo "====================================="
echo "Compiling: $MAP_NAME"
echo "Mode: $MODE"
echo "====================================="

# Convert paths to Windows format for Wine
set WIN_GAME_DIR (winepath -w "$GAME_DIR" 2>/dev/null)
set WIN_VMF_PATH (winepath -w "$VMF_PATH" 2>/dev/null)
set WIN_MAP_PATH (winepath -w "$MAP_DIR/$MAP_NAME" 2>/dev/null)

cd "$SDK_BIN"

# VBSP - Convert VMF to BSP
echo ""
echo "[1/3] Running VBSP..."
wine vbsp.exe -game "$WIN_GAME_DIR" "$WIN_VMF_PATH" 2>&1 | grep -v "^wine:" | grep -v "^[0-9a-f]*:fixme"
if test $pipestatus[1] -ne 0
    echo "VBSP failed!"
    exit 1
end

# VVIS - Calculate visibility
echo ""
echo "[2/3] Running VVIS..."
if test "$MODE" = "fast"
    wine vvis.exe -game "$WIN_GAME_DIR" -fast "$WIN_MAP_PATH" 2>&1 | grep -v "^wine:" | grep -v "^[0-9a-f]*:fixme"
else
    wine vvis.exe -game "$WIN_GAME_DIR" "$WIN_MAP_PATH" 2>&1 | grep -v "^wine:" | grep -v "^[0-9a-f]*:fixme"
end

# VRAD - Calculate lighting
echo ""
echo "[3/3] Running VRAD..."
if test "$MODE" = "fast"
    wine vrad.exe -game "$WIN_GAME_DIR" -fast -ldr "$WIN_MAP_PATH" 2>&1 | grep -v "^wine:" | grep -v "^[0-9a-f]*:fixme"
else
    wine vrad.exe -game "$WIN_GAME_DIR" -both -final "$WIN_MAP_PATH" 2>&1 | grep -v "^wine:" | grep -v "^[0-9a-f]*:fixme"
end

# Check for output
set BSP_FILE "$MAP_DIR/$MAP_NAME.bsp"
if test -f "$BSP_FILE"
    echo ""
    echo "====================================="
    echo "Compile complete!"
    echo "BSP: $BSP_FILE"
    set BSP_SIZE (du -h "$BSP_FILE" | cut -f1)
    echo "Size: $BSP_SIZE"
    echo "====================================="
    
    # Interactive prompt for copying
    if isatty stdin
        read -P "Copy to TF2 maps folder? [y/N] " -n 1 confirm
        if test "$confirm" = "y" -o "$confirm" = "Y"
            cp "$BSP_FILE" "$GAME_DIR/maps/"
            echo "Copied to $GAME_DIR/maps/"
        end
    else
        echo "Run: cp \"$BSP_FILE\" \"$GAME_DIR/maps/\" to install"
    end
else
    echo "Warning: BSP file not found at expected location"
    find "$MAP_DIR" -name "*.bsp" -newer "$VMF_PATH" 2>/dev/null
    exit 1
end
