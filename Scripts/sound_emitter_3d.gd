extends Node3D

@export var default_stream: AudioStream
@export var default_fade_time: float = 0.25
@export var base_volume_db: float = -6.0
@export var sequence_overlap: float = 0.08 # İlk ses bitmeden kaç sn önce ikinci sesin gireceği

@onready var player_a: AudioStreamPlayer3D = $Player3D
var player_b: AudioStreamPlayer3D

var active_player: AudioStreamPlayer3D
var fade_tween: Tween
var sequence_tween: Tween
var is_stopping: bool = false

func _ready() -> void:
	# Mevcut Player3D'nin tüm 3D ses ayarlarını (Bus, Max Db, Unit Size vb.) kopyalayan ikinci kanal
	player_b = player_a.duplicate() as AudioStreamPlayer3D
	player_b.autoplay = false
	add_child(player_b)
	active_player = player_a

	if default_stream != null and player_a.stream == null:
		player_a.stream = default_stream

	player_a.volume_db = base_volume_db
	player_b.volume_db = -80.0

func _get_inactive_player() -> AudioStreamPlayer3D:
	return player_b if active_player == player_a else player_a

func _kill_tweens() -> void:
	if fade_tween and fade_tween.is_running():
		fade_tween.kill()
	if sequence_tween and sequence_tween.is_running():
		sequence_tween.kill()

func play_sequence(first_stream: AudioStream, second_stream: AudioStream, loop_second: bool = false, overlap: float = -1.0) -> void:
	_kill_tweens()
	is_stopping = false

	if first_stream == null:
		if second_stream != null:
			if loop_second:
				play_loop(second_stream)
			else:
				play_one_shot(second_stream)
		return

	player_a.stop()
	player_b.stop()
	active_player = player_a

	player_a.stream = first_stream
	player_a.pitch_scale = randf_range(0.97, 1.03)
	player_a.volume_db = base_volume_db
	player_a.play()

	if second_stream == null:
		return

	var actual_overlap := sequence_overlap if overlap < 0.0 else overlap
	var first_len := first_stream.get_length() / maxf(player_a.pitch_scale, 0.01)

	if first_len > 0.0:
		var trigger_delay := maxf(0.0, first_len - actual_overlap)
		var crossfade_dur := minf(actual_overlap, first_len * 0.5)

		sequence_tween = create_tween()
		sequence_tween.tween_interval(trigger_delay)
		sequence_tween.tween_callback(_transition_to_second.bind(second_stream, crossfade_dur))
	else:
		player_a.finished.connect(_transition_to_second.bind(second_stream, 0.02), CONNECT_ONE_SHOT)

func _transition_to_second(second_stream: AudioStream, crossfade_dur: float) -> void:
	if is_stopping:
		return

	player_b.stream = second_stream
	player_b.pitch_scale = 1.0
	player_b.volume_db = -40.0 if crossfade_dur > 0.005 else base_volume_db
	player_b.play()
	active_player = player_b

	if crossfade_dur > 0.005:
		fade_tween = create_tween()
		fade_tween.set_parallel(true)
		fade_tween.tween_property(player_a, "volume_db", -50.0, crossfade_dur).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN)
		fade_tween.tween_property(player_b, "volume_db", base_volume_db, crossfade_dur).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_OUT)
		fade_tween.chain().tween_callback(player_a.stop)
	else:
		player_a.stop()

func play_loop(stream: AudioStream = null, pitch: float = 1.0, fade_in_time: float = 0.08) -> void:
	var target_stream := stream if stream != null else default_stream
	if target_stream == null:
		return

	if active_player.playing and active_player.stream == target_stream and not is_stopping:
		active_player.pitch_scale = pitch
		return

	_kill_tweens()
	is_stopping = false

	var other := _get_inactive_player()
	if other.playing:
		other.stop()

	active_player.stream = target_stream
	active_player.pitch_scale = pitch
	if not active_player.playing:
		active_player.volume_db = -35.0
		active_player.play()

	fade_tween = create_tween()
	fade_tween.tween_property(active_player, "volume_db", base_volume_db, fade_in_time).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_OUT)

func stop_loop(fade_time: float = -1.0) -> void:
	if sequence_tween and sequence_tween.is_running():
		sequence_tween.kill()

	var other := _get_inactive_player()
	if other.playing:
		other.stop()

	if not active_player.playing or is_stopping:
		return

	is_stopping = true
	var duration := default_fade_time if fade_time < 0.0 else fade_time
	if fade_tween and fade_tween.is_running():
		fade_tween.kill()

	fade_tween = create_tween()
	fade_tween.set_parallel(true)
	fade_tween.tween_property(active_player, "volume_db", -40.0, duration).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_OUT)
	fade_tween.tween_property(active_player, "pitch_scale", 0.7, duration).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_OUT)
	fade_tween.chain().tween_callback(_on_stop_finished)

func _on_stop_finished() -> void:
	player_a.stop()
	player_b.stop()
	player_a.pitch_scale = 1.0
	player_b.pitch_scale = 1.0
	player_a.volume_db = base_volume_db
	player_b.volume_db = base_volume_db
	is_stopping = false

func play_one_shot(stream: AudioStream = null, pitch_min: float = 0.95, pitch_max: float = 1.05) -> void:
	var target_stream := stream if stream != null else default_stream
	if target_stream == null:
		return

	_kill_tweens()
	is_stopping = false

	var prev_player := active_player
	var next_player := _get_inactive_player()

	next_player.stream = target_stream
	next_player.pitch_scale = randf_range(pitch_min, pitch_max)
	next_player.volume_db = base_volume_db
	next_player.play()
	active_player = next_player

	if prev_player.playing:
		fade_tween = create_tween()
		fade_tween.tween_property(prev_player, "volume_db", -50.0, 0.05).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN)
		fade_tween.tween_callback(prev_player.stop)
