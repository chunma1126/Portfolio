// 프로젝트에서 DataboxFacade를 사용할 때, 자주 쓰이는 중복 변수들을 담아두는 클래스
public static class Table
{
    public const string PHONE_TABLE = "PhoneData";
    public const string RADIO_TABLE = "RadioData";
    public const string INGAME_TABLE = "InGameData";
    public const string NPC_DESCRIPTION_TABLE = "NPCDescriptionData";
    public const string PLAYER_DESCRIPTION_TABLE = "PlayerDescriptionData";
    public const string GUIDE_TABLE = "GuideData";
    public const string ENDING_TABLE = "EndingData";
    public const string SPECIAL_NPC_DESCRIPTION_TABLE = "SpecialNPCDescription";
    public const string SPECIAL_NPC_NORMAL_DESCRIPTION_TABLE = "SpecialNPCNormalDescriptionData";
    public const string ITEM_TABLE = "ItemData";
    public const string MANUAL_TABLE = "ManualData";
    public const string SEARCH_TABLE = "SearchData";
    public const string SOUND_TABLE = "SoundData";
    public const string SHOPPING_TABLE = "ShoppingData";
}

public static class Sheet
{
    public const string PHONE_BRIEFING_DATA = "PhoneBriefingData";
    public const string PHONE_DATA = "PhoneData";
    public const string MAP_DATA = "MapData";
    public const string RADIO_DATA = "RadioData";
    public const string INGAME_DATA = "InGameData";
    public const string NPC_DESCRIPTION = "NPCDescription";
    public const string PLAYER_DESCRIPTION = "PlayerDescription";
    public const string GUIDE_DATA = "GuideData";
    public const string ENDING_DATA = "EndingData";
    public const string SPECIAL_NPC_DESCRIPTION = "SpecialNPCDescription";
    public const string SPECIAL_NPC_NORMAL_DESCRIPTION = "SpecialNPCNormalDescription";
    public const string ITEM_DATA = "ItemData";
    public const string MANUAL_DATA = "ManualData";
    public const string SEARCH_DATA = "SearchData";
    public const string SOUND_DATA = "SoundData";
    public const string SHOPPING_DATA = "ShoppingData";
}

public static class Row
{
	public const string INGAME_ROW = "Default";
}
	
public static class Column
{
	public const string KEY_COLUMN = "Key";
	
	#region Phone
	public const string DAY_COLUMN = "Day";
	public const string DAY_ANIMATION_INDEX_KEY = "DayAnimationIndexKey";
	public const string BRANCH_COLUMN = "Branch";
	public const string NPC_KEY_COLUMN = "NpcKey";
	public const string PHONE_CHOICE_TYPE = "C{0}_Type";
	public const string PHONE_CHOICE_DESC_KEY = "C{0}_DescKey";
	public const string PHONE_CHOICE_NEXT_ID = "C{0}_NextId";
	public const string PHONE_IMAGE_PATH = "ImagePath";
	public const string PHONE_TUTORIAL_IMAGE_PATH = "TutorialImagePath";
	public const string PHONE_CALLER = "Caller";
	#endregion
		
	#region Radio
	public const string RADIO_DESCRIPTION_KEY = "RadioDescriptionKey";
	public const string RADIO_TARGET_ANGLE = "TargetAngle";
	public const string RADIO_SPRITE_PATH = "ScreenSpritePath";
	#endregion
	
	#region InGame
	public const string INGAME_TOTAL_APPROVE_NPC_COUNT = "TotalApproveCount";
	public const string INGAME_TOTAL_DENY_NPC_COUNT = "TotalDenyCount";
	public const string INGAME_TOTAL_KILL_NPC_COUNT = "TotalKillCount";
	#endregion
	
	#region NPC_DESCRIPTION
	public const string NPC_DESCRIPTION_TYPE = "Type";
	
	#endregion
	
	#region SPECIAL_NPC_DESCRIPTION
	public const string SPECIAL_CHOICE_KEY = "Player_Choice_{0}_Key";
	public const string SPECIAL_CHOICE_NEXT_ID = "NextId_{0}";
	public const string SPECIAL_CHOICE_EVENT_ID = "C{0}_Event";
	public const string SPECIAL_NPC_IMAGE_PATH = "NPCImagePathKey";
	#endregion
	
	#region PLAYER_DESCRIPTION
	public const string PLAYER_DESCRIPTION_TYPE = "Type";
	public const string PLAYER_DESCRIPTION_DESCRIPTION_KEY = "DescriptionKey";
	#endregion
	
	#region GUIDE
	public const string GUIDE_TYPE = "Type";
	public const string GUIDE_SPRITE_PATH = "SpritepPath";
	public const string GUIDE_DESCRIPTION_KEY = "DescriptionKey";
	#endregion
	
	#region Ending
	public const string ENDING_TYPE = "EndingType";
	public const string ENDING_SPINE_PATH = "SpinePath";
	#endregion
	
	#region Item
	public const string ITEM_NAME_KEY = "ItemNameKey";
	public const string ITEM_CATEGORY = "Category";
	public const string ITEM_TYPE = "ItemType";
	public const string ITEM_PRICE = "Price";
	public const string ITEM_SPRITE_NAME_PATH = "ItemSpriteName";
	public const string ITEM_PROP_NAME_PATH = "ItemPropName";
	public const string ITEM_SHOW_ON_BOARD = "ShowOnBoard";
	public const string ITEM_IS_STORY_ITEM = "IsStoryItem";
	#endregion
	
	#region Manual
	public const string MANUAL_FOLDER_KEY = "Folder";
	public const string MANUAL_SUB_FOLDER_KEY = "SubFolder";
	public const string MANUAL_DESCRIPTION_KEY = "DescriptionKey";
	public const string MANUAL_ID_KEY = "Id";
	public const string MANUAL_DAY_KEY = "Day";
	#endregion
	
	#region Search
	public const string SEARCH_WINDOW_NAME_KEY = "WindowName";
	public const string SEARCH_TAB_KEY = "Tab";
	public const string SEARCH_CATEGORY_KEY = "Category";
	public const string SEARCH_OPEN_DAY_KEY = "OpenDay";
	#endregion
	
	#region Search
	public const string SOUND_NAME = "SoundName";
	public const string SOUND_PATH_NAME = "SoundPath";
	#endregion
	
	#region Shopping
	public const string SHOPPING_ITEM_ID = "ItemIdKey";
	public const string SHOPPING_ITEM_PRICE = "ItemPrice";
	public const string SHOPPING_PLAYER_ORDER_DESCRIPTION_KEY = "PlayerOrderDescriptionKey";
	public const string SHOPPING_NPC_REACT_DESCRIPTION_KEY = "NPCReactDescriptionKey";
	public const string SHOPPING_ITEM_PREFAB_PATH = "ItemPrefabPath";
	public const string SHOPPING_ITEM_SPAWN_POSITION = "SpawnPosition";
	public const string SHOPPING_ITEM_SPAWN_ROTATION = "SpawnRotation";
	#endregion
}