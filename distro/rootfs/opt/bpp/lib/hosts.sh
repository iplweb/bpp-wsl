# shellcheck shell=bash
# Obsluga listy hostow (CSV): localhost, adresy IPv4 i nazwa komputera w sieci lokalnej (mDNS: <nazwa>.local).

BPP_HTTPS_PORT=8443

_hosts_is_ipv4() {
  local ip="$1" octet
  local -a parts
  [[ "$ip" =~ ^[0-9]{1,3}(\.[0-9]{1,3}){3}$ ]] || return 1
  IFS=. read -ra parts <<<"$ip"
  for octet in "${parts[@]}"; do
    ((10#$octet <= 255)) || return 1
  done
}

# _hosts_is_mdns <nazwa> -> 0 dla jednoczlonowej nazwy mDNS, np. winbpp.local.
_hosts_is_mdns() {
  [[ "$1" =~ ^[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?\.local$ ]]
}

# hosts_mdns_name <csv> -> nazwa .local z listy (pusto, gdy jej nie ma).
hosts_mdns_name() {
  local h
  local -a items
  IFS=, read -ra items <<<"$1"
  for h in "${items[@]}"; do
    if _hosts_is_mdns "$h"; then
      echo "$h"
      return 0
    fi
  done
}

# hosts_with_computer_name <csv> <nazwa> -> csv z dopisana <nazwa>.local; bez zmian, gdy nazwy nie ma, nie nadaje
# sie na nazwe mDNS (np. polskie litery, podkreslenie) albo jest juz na liscie.
hosts_with_computer_name() {
  local csv="$1" name="${2,,}.local"
  if [ -n "$2" ] && _hosts_is_mdns "$name" && [[ ",$csv," != *",$name,"* ]]; then
    csv+=",$name"
  fi
  echo "$csv"
}

# hosts_validate <csv> -> 0 gdy kazdy element to localhost, IPv4 albo nazwa .local.
hosts_validate() {
  local csv="$1" h
  local -a items
  [ -n "$csv" ] || return 1
  [[ "$csv" != *$'\n'* ]] || return 1
  # Caly lancuch naraz: brak pustych elementow, przecinkow na brzegach i podwojnych.
  [[ "$csv" =~ ^[a-z0-9.-]+(,[a-z0-9.-]+)*$ ]] || return 1
  IFS=, read -ra items <<<"$csv"
  for h in "${items[@]}"; do
    [ "$h" = localhost ] || _hosts_is_ipv4 "$h" || _hosts_is_mdns "$h" || return 1
  done
}

# hosts_render_env <csv> -> zawartosc hosts.env na stdout.
hosts_render_env() {
  local csv="$1" h origins=""
  local -a items
  hosts_validate "$csv" || return 1
  IFS=, read -ra items <<<"$csv"
  for h in "${items[@]}"; do
    origins+="${origins:+,}https://${h}:${BPP_HTTPS_PORT}"
  done
  if [ "$csv" = localhost ]; then
    echo "DJANGO_BPP_HOSTNAME=localhost"
  else
    echo "DJANGO_BPP_HOSTNAMES=$csv"
  fi
  echo "DJANGO_BPP_CSRF_EXTRA_ORIGINS=$origins"
}
