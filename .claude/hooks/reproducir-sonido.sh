#!/usr/bin/env bash
# Reproduce un sonido de .claude/sounds desde los hooks Notification y Stop de Claude Code.
# Funciona en Linux, macOS y Windows (Claude Code ejecuta los hooks con Git Bash en Windows).
# Uso: reproducir-sonido.sh <nombre>   (p. ej. "notification" -> .claude/sounds/notification.wav)
# Nunca falla: si no hay reproductor o fichero, termina con 0 sin mostrar nada.

nombre="${1:-notification}"
dir_script="$(cd "$(dirname "${BASH_SOURCE[0]}")" 2>/dev/null && pwd)"
fichero="${dir_script}/../sounds/${nombre}.wav"

[ -f "$fichero" ] || exit 0

existe() { command -v "$1" >/dev/null 2>&1; }

case "$(uname -s 2>/dev/null)" in
  Darwin)
    existe afplay && afplay "$fichero"
    ;;
  MINGW* | MSYS* | CYGWIN*)
    ruta_win="$fichero"
    existe cygpath && ruta_win="$(cygpath -w "$fichero")"
    ps=""
    if existe powershell.exe; then ps=powershell.exe; elif existe pwsh; then ps=pwsh; fi
    [ -n "$ps" ] && "$ps" -NoProfile -NonInteractive -Command \
      "(New-Object System.Media.SoundPlayer '$ruta_win').PlaySync()"
    ;;
  *)
    # Linux (PipeWire, PulseAudio, ALSA o ffmpeg, el primero que exista).
    if existe pw-play; then pw-play "$fichero"
    elif existe paplay; then paplay "$fichero"
    elif existe aplay; then aplay -q "$fichero"
    elif existe ffplay; then ffplay -nodisp -autoexit -loglevel quiet "$fichero"
    fi
    ;;
esac >/dev/null 2>&1

exit 0
