using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

//https://www.youtube.com/watch?v=--LB7URk60A&t=321s
//https://github.com/Unity-Technologies/uGUI/blob/main/com.unity.ugui/Runtime/UGUI/UI/Core/Graphic.cs

public class UILineRenderer : MaskableGraphic
{
    public Vector2Int gridSize;
    public List<Vector2> points;
    public int positionCount;
    
    public float thickness = 10f;

    private float width;
    private float height;
    private float unitWidth;
    private float unitHeight;

    protected override void OnPopulateMesh(VertexHelper vh){
        vh.Clear();

        width = rectTransform.rect.width;
        height = rectTransform.rect.height;

        unitWidth = width / (float)gridSize.x;
        unitHeight = height / (float)gridSize.y;

        if (points.Count < 2){
            return;
        }
        float angle = 0;

        for (int i=0; i<points.Count; i++){
            Vector2 point = points[i];
            
            if (i < points.Count-1){
                angle = getAngle(points[i], points[i+1]) + 90f;
            }
            drawVerticiesForPoint(point, vh, angle);
        }
        for (int i=0; i<points.Count-1; i++){
            int j = i*2;
            vh.AddTriangle(j+0, j+1, j+3);
            vh.AddTriangle(j+3, j+2, j+0);
        }
    }

    void drawVerticiesForPoint(Vector2 point, VertexHelper vh, float angle){
        UIVertex vertex = UIVertex.simpleVert;
        vertex.color = color;

        vertex.position = Quaternion.Euler(0, 0, angle) * new Vector3(-thickness/2, 0);
        vertex.position += new Vector3(unitWidth * point.x, unitHeight * point.y);
        vh.AddVert(vertex);

        vertex.position = Quaternion.Euler(0, 0, angle) * new Vector3(thickness/2, 0);
        vertex.position += new Vector3(unitWidth * point.x, unitHeight * point.y);
        vh.AddVert(vertex);
    }

    public float getAngle(Vector2 me, Vector2 target){
        return (float)(Mathf.Atan2(target.y - me.y, target.x - me.x) * (180/Mathf.PI));
    }

    protected internal void setPosition(int index, Vector2 position){
        setPositionNoPush(index, position);
        UpdateGeometry();
    }
    protected internal void setPositionNoPush(int index, Vector2 position){
        if (points.Count < positionCount){
            points.Add(position);
        }
        else{
            points[index] = position;
        }
    }
    protected internal void finishSetPosition(){
        //split this in the hopes that it's less taxing
        UpdateGeometry();
    }
    protected internal void changePositionCount(int newct){
        positionCount = newct;
        points = new List<Vector2>(positionCount);
    }
    protected internal void clearScreen(){
        changePositionCount(0);
        UpdateGeometry();
    }
}