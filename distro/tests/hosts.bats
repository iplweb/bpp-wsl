@test "single localhost -> HOSTNAME mode" {
  run bash -c 'source lib/hosts.sh; hosts_render_env localhost'
  [[ "$output" == *"DJANGO_BPP_HOSTNAME=localhost"* ]]
  [[ "$output" != *"DJANGO_BPP_HOSTNAMES"* ]]
  [[ "$output" == *"DJANGO_BPP_CSRF_EXTRA_ORIGINS=https://localhost:8443"* ]]
}
@test "LAN ips -> HOSTNAMES mode with ports in CSRF" {
  run bash -c 'source lib/hosts.sh; hosts_render_env localhost,192.168.1.50,10.0.0.7'
  [[ "$output" == *"DJANGO_BPP_HOSTNAMES=localhost,192.168.1.50,10.0.0.7"* ]]
  [[ "$output" != *"DJANGO_BPP_HOSTNAME="* ]]
  [[ "$output" == *"DJANGO_BPP_CSRF_EXTRA_ORIGINS=https://localhost:8443,https://192.168.1.50:8443,https://10.0.0.7:8443"* ]]
}
@test "validate rejects junk" {
  run bash -c 'source lib/hosts.sh; hosts_validate "localhost,evil.com"'; [ "$status" -ne 0 ]
  run bash -c 'source lib/hosts.sh; hosts_validate "localhost,1.2.3.4;rm"'; [ "$status" -ne 0 ]
  run bash -c 'source lib/hosts.sh; hosts_validate "localhost,192.168.0.1"'; [ "$status" -eq 0 ]
}
@test "validate rejects trailing comma, newline, empty, octet > 255" {
  run bash -c 'source lib/hosts.sh; hosts_validate "localhost,"'; [ "$status" -ne 0 ]
  run bash -c 'source lib/hosts.sh; hosts_validate ",localhost"'; [ "$status" -ne 0 ]
  run bash -c 'source lib/hosts.sh; hosts_validate "localhost,,1.2.3.4"'; [ "$status" -ne 0 ]
  run bash -c 'source lib/hosts.sh; hosts_validate $'"'"'localhost\nFOO=1'"'"; [ "$status" -ne 0 ]
  run bash -c 'source lib/hosts.sh; hosts_validate ""'; [ "$status" -ne 0 ]
  run bash -c 'source lib/hosts.sh; hosts_validate "999.1.1.1"'; [ "$status" -ne 0 ]
  run bash -c 'source lib/hosts.sh; hosts_render_env "localhost,"'; [ "$status" -ne 0 ]
}
@test "computer name: valid one is appended, invalid or missing one is ignored" {
  run bash -c 'source lib/hosts.sh; hosts_with_computer_name localhost,10.0.0.7 WinBPP'; [ "$output" = localhost,10.0.0.7,winbpp.local ]
  run bash -c 'source lib/hosts.sh; hosts_with_computer_name localhost ""'; [ "$output" = localhost ]
  run bash -c 'source lib/hosts.sh; hosts_with_computer_name localhost "zażółć"'; [ "$output" = localhost ]
  run bash -c 'source lib/hosts.sh; hosts_with_computer_name localhost "a_b"'; [ "$output" = localhost ]
  run bash -c 'source lib/hosts.sh; hosts_with_computer_name localhost "x,evil"'; [ "$output" = localhost ]
  run bash -c 'source lib/hosts.sh; hosts_with_computer_name localhost,a.local a'; [ "$output" = localhost,a.local ]
}
@test "validate accepts a single-label .local name only" {
  run bash -c 'source lib/hosts.sh; hosts_validate localhost,win-bpp.local'; [ "$status" -eq 0 ]
  run bash -c 'source lib/hosts.sh; hosts_validate localhost,a.b.local'; [ "$status" -ne 0 ]
  run bash -c 'source lib/hosts.sh; hosts_validate localhost,-a.local'; [ "$status" -ne 0 ]
  run bash -c 'source lib/hosts.sh; hosts_render_env localhost,a.local'
  [[ "$output" == *"DJANGO_BPP_HOSTNAMES=localhost,a.local"* && "$output" == *"https://a.local:8443"* ]]
}
