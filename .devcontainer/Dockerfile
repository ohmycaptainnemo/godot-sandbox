# Godot .NET dev image: Godot editor + .NET SDK + the libraries the editor
# needs to open a window, draw with the GPU and play sound.
#
# Keep these two versions in step with each other:
#   Godot 4.8        -> .NET 10
#   Godot 4.7 and older (4.x) -> .NET 8
ARG DOTNET_VERSION=10.0
FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION}-noble

ARG GODOT_VERSION=4.8
ARG GODOT_RELEASE=stable

ENV NUGET_XMLDOC_MODE=none
# 1. System libraries. Godot is one self-contained binary, but it loads the
#    host's windowing, graphics and audio libraries at runtime, and a bare
#    server image has none of them.
RUN apt-get update && apt-get install -y --no-install-recommends \
      ca-certificates curl unzip git \
      # window + input (X11)
      libx11-6 libxcursor1 libxinerama1 libxrandr2 libxi6 libxext6 libxrender1 libxkbcommon0 \
      # graphics: OpenGL, Vulkan and the Mesa drivers behind them
      libgl1 libegl1 libgl1-mesa-dri libvulkan1 mesa-vulkan-drivers \
      # audio
      libasound2t64 libpulse0 \
      # fonts, desktop integration, game controllers
      libfontconfig1 libdbus-1-3 libudev1 \
    && rm -rf /var/lib/apt/lists/*

# 2. Godot .NET editor. The binary and its GodotSharp/ folder must stay side
#    by side, so both live in /opt/godot and the binary is renamed to "godot".
RUN case "$(uname -m)" in \
      x86_64)  godot_arch=x86_64 ;; \
      aarch64) godot_arch=arm64 ;; \
      *) echo "Unsupported CPU: $(uname -m)" >&2; exit 1 ;; \
    esac \
    && curl -fsSL -o /tmp/godot.zip \
      "https://github.com/godotengine/godot/releases/download/${GODOT_VERSION}-${GODOT_RELEASE}/Godot_v${GODOT_VERSION}-${GODOT_RELEASE}_mono_linux_${godot_arch}.zip" \
    && unzip -q /tmp/godot.zip -d /tmp/godot \
    && mv "/tmp/godot/Godot_v${GODOT_VERSION}-${GODOT_RELEASE}_mono_linux_${godot_arch}" /opt/godot \
    && mv "/opt/godot/Godot_v${GODOT_VERSION}-${GODOT_RELEASE}_mono_linux.${godot_arch}" /opt/godot/godot \
    && rm -rf /tmp/godot /tmp/godot.zip
ENV PATH="/opt/godot:${PATH}"

# 3. A normal (non-root) user with UID 1000, the usual UID of the first user
#    on a Linux machine. Matching UIDs is what lets the container talk to
#    your display and sound server and keeps project files owned by you.
#    (Ubuntu images ship a placeholder "ubuntu" user on UID 1000; replace it.)
RUN (userdel -r ubuntu 2>/dev/null || true) \
    && useradd --create-home --shell /bin/bash --uid 1000 dev
USER dev

# 4. Pre-create the folders that the dev container mounts volumes onto, so
#    the volumes start out owned by "dev" instead of root.
RUN mkdir -p /home/dev/.config/godot \
             /home/dev/.local/share/godot \
             /home/dev/.cache/godot \
             /home/dev/.nuget/packages
