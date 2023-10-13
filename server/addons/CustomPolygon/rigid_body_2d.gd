extends RigidBody2D
class_name PolygonRigidBody2D

@onready var polygon = $Polygon2D

func _ready():
	var polygon_global_position = polygon.global_position
	var polygon_center = get_polygon_center()
	global_position += polygon_center + polygon.position
	polygon.global_position = polygon_global_position
	var collision_shape = CollisionPolygon2D.new()
	collision_shape.polygon = offset_polygon_points(polygon_center)
	add_child(collision_shape)


func offset_polygon_points(center: Vector2):
	var adjusted_points = []
	for point in polygon.polygon:
		adjusted_points.append(point - center)
	return adjusted_points


func get_polygon_center():
	var center_weight = polygon.polygon.size()
	var center = Vector2(0, 0)
	for point in polygon.polygon:
		center.x += point.x / center_weight
		center.y += point.y / center_weight
	return center
