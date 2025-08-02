//using UnityEngine;
//using UnityEditor;
//using UnityEditorInternal;
//using System.Collections.Generic;

//[CustomPropertyDrawer(typeof(DialogueChoice))]
//public class DialogueChoiceDrawer : PropertyDrawer
//{
//    private ReorderableList choiceList;

//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        InitList(property);
//        return choiceList.GetHeight();
//    }

//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        InitList(property);
//        choiceList.DoList(position);
//    }

//    private void InitList(SerializedProperty property)
//    {
//        if (choiceList != null) return;

//        var choicesProp = property.FindPropertyRelative("choices");
//        var nextIndexesProp = property.FindPropertyRelative("nextDialogueIndexes");
//        var givesQuestProp = property.FindPropertyRelative("givesQuest");
//        var requiredQuestIDsProp = property.FindPropertyRelative("requiredQuestIDPerChoice");

//        // Inisialisasi array questID jika belum sesuai
//        SyncArrayLength(requiredQuestIDsProp, choicesProp.arraySize);

//        choiceList = new ReorderableList(property.serializedObject, choicesProp, true, true, true, true);
//        choiceList.drawHeaderCallback = rect => EditorGUI.LabelField(rect, "Dialogue Choices");

//        choiceList.elementHeight = EditorGUIUtility.singleLineHeight * 2 + 8f;


//        choiceList.drawElementCallback = (rect, index, isActive, isFocused) =>
//        {
//            var choice = choicesProp.GetArrayElementAtIndex(index);
//            var nextIndex = nextIndexesProp.GetArrayElementAtIndex(index);
//            var givesQuest = givesQuestProp.GetArrayElementAtIndex(index);
//            var questID = requiredQuestIDsProp.GetArrayElementAtIndex(index);

//            float lineHeight = EditorGUIUtility.singleLineHeight;
//            float vSpacing = 2f;

//            rect.y += vSpacing;

//            // Baris 1: pilihan dialog
//            EditorGUI.PropertyField(
//                new Rect(rect.x, rect.y, rect.width, lineHeight),
//                choice, new GUIContent($"Choice {index + 1}")
//            );

//            rect.y += lineHeight + vSpacing;

//            // Baris 2: Next, Give, Req ID
//            float third = rect.width / 3f;
//            float hSpacing = 5f;

//            EditorGUI.PropertyField(
//                new Rect(rect.x, rect.y, third - hSpacing, lineHeight),
//                nextIndex, new GUIContent("Next"));

//            EditorGUI.PropertyField(
//                new Rect(rect.x + third + hSpacing, rect.y, third - hSpacing * 2, lineHeight),
//                givesQuest, new GUIContent("Give"));

//            EditorGUI.PropertyField(
//                new Rect(rect.x + 2 * third + hSpacing * 2, rect.y, third - hSpacing * 2, lineHeight),
//                questID, new GUIContent("Req ID"));
//        };


//        choiceList.onAddCallback = list =>
//        {
//            ReorderableList.defaultBehaviours.DoAddButton(list);

//            SyncArrayLength(nextIndexesProp, choicesProp.arraySize);
//            SyncArrayLength(givesQuestProp, choicesProp.arraySize);
//            SyncArrayLength(requiredQuestIDsProp, choicesProp.arraySize);
//        };

//        choiceList.onRemoveCallback = list =>
//        {
//            ReorderableList.defaultBehaviours.DoRemoveButton(list);

//            SyncArrayLength(nextIndexesProp, choicesProp.arraySize);
//            SyncArrayLength(givesQuestProp, choicesProp.arraySize);
//            SyncArrayLength(requiredQuestIDsProp, choicesProp.arraySize);
//        };
//    }

//    private void SyncArrayLength(SerializedProperty prop, int targetLength)
//    {
//        while (prop.arraySize < targetLength)
//            prop.InsertArrayElementAtIndex(prop.arraySize);
//        while (prop.arraySize > targetLength)
//            prop.DeleteArrayElementAtIndex(prop.arraySize);
//    }
//}

