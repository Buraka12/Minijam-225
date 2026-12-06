extends Node3D

@export var default_stream: AudioStream
@export var default_fade_time: float = 0.25

var next_stream : AudioStream = null
var next_loop : bool = false

@onready var player : AudioStreamPlayer3D = $Player3D
var fade_tween: Tween

func _ready() -> void:
	
	player.finished.connect(_on_player_finished)
	
	if default_stream != null and player.stream == null:
		player.stream = default_stream

func play_sequence(first_stream: AudioStream, second_stream: AudioStream, loop_second: bool = false) -> void:
	if player.playing:
		return
	next_stream = second_stream
	next_loop = loop_second
	play_one_shot(first_stream)

func _on_player_finished():
	if next_stream == null:
		return
	if next_loop:
		play_loop(next_stream)
	else:
		play_one_shot(next_stream)
	next_stream = null

func play_loop(stream: AudioStream = null,pitch: float = 1.0,fade_in_time:float=0.08) -> void:
	if stream != null:
		player.stream = stream
	if player.stream == null:
		return
	if fade_tween and fade_tween.is_running():
		fade_tween.kill()
	
	player.pitch_scale = pitch
	if not player.playing:
		player.volume_db = -60.0
		player.play()
	
	fade_tween = create_tween()
	fade_tween.tween_property(player, "volume_db", 0.0, fade_in_time).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_OUT)

func stop_loop(fade_time: float = -1.0):
	if not player.playing:
		return
	
	var duration := default_fade_time if fade_time < 0.0 else fade_time
	if fade_tween and fade_tween.is_running():
		fade_tween.kill()
	
	fade_tween = create_tween()
	fade_tween.set_parallel(true)
	fade_tween.tween_property(player,"volume_db",-40.0,duration).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_OUT)
	fade_tween.tween_property(player,"pitch_scale",0.7,duration).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_OUT)
	fade_tween.chain().tween_callback(player.stop)

func play_one_shot(stream: AudioStream = null, pitch_min: float = 0.95,pitch_max: float = 1.05) -> void:
	if stream != null:
		player.stream = stream
	if player.stream == null or player.playing:
		return
	player.pitch_scale = randf_range(pitch_min,pitch_max)
	player.volume_db = 0.0
	player.play()
