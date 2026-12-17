using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Cysharp.Threading.Tasks;
using Databox;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

// DataboxObjectManager 를 감싸는 파사드.
// 인게임 코드가 Databox 타입에 의존하지 않도록 기본 타입으로 변환해 넘긴다.
// VContainer 로 주입받아 사용하며, 씬마다 다른 매니저 에셋을 SerializeField 로 꽂아 테스트할 수 있다.
namespace Data
{
    public class DataboxFacade : MonoBehaviour
    {
        [SerializeField] private DataboxObjectManager databoxManager;


        #region Load

        public async UniTask LoadAsync(IEnumerable<string> databoxNames)
        {
            var parallel = Enumerable.Select(databoxNames, databoxName => databoxManager.LoadAsync(databoxName));
            await UniTask.WhenAll(parallel);
        }

        public async UniTask LoadAllAsync(Action<float> callbackEach = null)
        {
            // 지역함수로 이벤트 등록
            // 개별 로딩 될 때마다 로딩 진행률 반환
            void LocalCallbackEach() { callbackEach?.Invoke(databoxManager.LoadingPercent); }

            // 로드
            await databoxManager.LoadAllAsync(LocalCallbackEach);
        }

        public void LoadAll()
        {
            databoxManager.LoadAll();
        }


        #endregion



        #region Save

        public void Save(string databoxName)
        {
            databoxManager.GetDataboxObject(databoxName).SaveDatabase();
        }

        // 에셋의 초기 DB를 복사해 RuntimeStore를 새로 만든다.
        // 파일 로드를 하지 않는 런타임 전용 데이터박스는 RuntimeStore가 없어
        // 쓰기가 에셋 DB로 폴백되는데, 읽기는 RuntimeStore만 조회하므로 값이 어긋난다.
        // 시작 시 이걸 호출해 읽기/쓰기가 같은 메모리 저장소를 보게 한다.
        public void ResetRuntime(string databoxName)
        {
            var databoxObject = databoxManager.GetDataboxObject(databoxName);
            if (databoxObject == null) return;

            databoxObject.RuntimeStore = RuntimeDataboxStore.FromDatabase(databoxObject.DB);
        }

        #endregion



        #region Set

        private bool SetData<T>(string databoxName, string tableName, string entryIdx, string valueIdx, DataboxType data) where T : DataboxType
        {
            var databoxObject = databoxManager.GetDataboxObject(databoxName);

            var successSetData = databoxObject.SetData<T>(tableName, entryIdx, valueIdx, data);
            if (!successSetData)
                databoxObject.AddData(tableName, entryIdx, valueIdx, data);

            // SetData 해보고, 없으면 AddData까지 하므로, 데이터셋은 항상 성공함
            return true;
        }

        public bool SetDataFloat(string tableName, string sheetName, string idx, string column, float value)
        {
            if (TrySetRuntimeFloat(tableName, sheetName, idx, column, value)) return true;

            return SetData<FloatType>(tableName, sheetName, idx, column, new FloatType(value));
        }

        public bool SetDataDouble(string tableName, string sheetName, string idx, string column, double value)
        {
            if (TrySetRuntimeDouble(tableName, sheetName, idx, column, value)) return true;

            return SetData<DoubleType>(tableName, sheetName, idx, column, new DoubleType(value));
        }

        public bool SetDataInt(string tableName, string sheetName, string idx, string column, int value)
        {
            if (TrySetRuntimeInt(tableName, sheetName, idx, column, value)) return true;

            return SetData<IntType>(tableName, sheetName, idx, column, new IntType(value));
        }

        public bool SetDataString(string tableName, string sheetName, string idx, string column, string value)
        {
            if (TrySetRuntimeString(tableName, sheetName, idx, column, value)) return true;

            return SetData<StringType>(tableName, sheetName, idx, column, new StringType(value));
        }

        public bool SetDataBool(string tableName, string sheetName, string idx, string column, bool value)
        {
            if (TrySetRuntimeBool(tableName, sheetName, idx, column, value)) return true;

            return SetData<BoolType>(tableName, sheetName, idx, column, new BoolType(value));
        }

        public bool SetDataDictionaryString(string tableName, string sheetName, string idx, string column, Dictionary<string, string> value)
        {
            if (TrySetRuntimeDictionaryString(tableName, sheetName, idx, column, value)) return true;

            return SetData<DictionaryStringType>(tableName, sheetName, idx, column, new DictionaryStringType(value));
        }

        #endregion


        #region Get

        // 런타임 조회는 RuntimeStore 단일 경로다.
        // 플레이 중 로드는 DataboxType DB 를 비우고 RuntimeStore 만 채우므로(DataboxObject.DeserializeOdinFileBytes),
        // 키/테이블/컬럼 부재는 "데이터 없음"으로 보고 조용히 defaultValue 를 반환하되,
        // 컬럼이 존재하는데 요청 타입이 다른 경우만 데이터 실수로 보고 개발 빌드에서 경고한다.
        // databox → RuntimeStore → 테이블 → 컬럼/행 해석의 공통 체인
        private bool TryResolveColumn(string databoxName, string tableName, string entryIdx, string valueIdx, out RuntimeDataboxColumn column, out int row)
        {
            column = null;
            row = -1;

            var databoxObject = databoxManager.GetDataboxObject(databoxName);
            if (databoxObject?.RuntimeStore == null) return false;
            if (!databoxObject.RuntimeStore.TryGetTable(tableName, out var table)) return false;

            return table.TryGetColumn(entryIdx, valueIdx, out column, out row);
        }

        private bool TryGetRuntimeColumn(
            string databoxName,
            string tableName,
            string entryIdx,
            string valueIdx,
            RuntimeDataboxValueKind kind,
            out RuntimeDataboxColumn column,
            out int row)
        {
            if (!TryResolveColumn(databoxName, tableName, entryIdx, valueIdx, out column, out row)) return false;
            if (column.Kind != kind)
            {
                WarnKindMismatch(databoxName, tableName, entryIdx, valueIdx, kind.ToString(), column.Kind);
                return false;
            }

            return true;
        }

        [System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        private static void WarnKindMismatch(string databoxName, string tableName, string entryIdx, string valueIdx, string expected, RuntimeDataboxValueKind actual)
        {
            Debug.LogWarning($"Databox 컬럼 타입 불일치: {databoxName}.{tableName}[{entryIdx}].{valueIdx} — 요청 {expected}, 실제 {actual}");
        }

        private bool TryGetRuntimeBool(string databoxName, string tableName, string entryIdx, string valueIdx, out bool data)
        {
            data = false;
            if (!TryGetRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.Bool, out var column, out var row))
                return false;

            return column.TryGetBool(row, out data);
        }

        private bool TryGetRuntimeInt(string databoxName, string tableName, string entryIdx, string valueIdx, out int data)
        {
            data = 0;
            if (!TryGetRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.Int, out var column, out var row))
                return false;

            return column.TryGetInt(row, out data);
        }

        private bool TryGetRuntimeFloat(string databoxName, string tableName, string entryIdx, string valueIdx, out float data)
        {
            data = 0f;
            if (!TryGetRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.Float, out var column, out var row))
                return false;

            return column.TryGetFloat(row, out data);
        }

        private bool TryGetRuntimeDouble(string databoxName, string tableName, string entryIdx, string valueIdx, out double data)
        {
            data = 0d;
            if (!TryGetRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.Double, out var column, out var row))
                return false;

            return column.TryGetDouble(row, out data);
        }

        private bool TryGetRuntimeBigInteger(string databoxName, string tableName, string entryIdx, string valueIdx, out BigInteger data)
        {
            data = BigInteger.Zero;
            if (!TryGetRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.BigInteger, out var column, out var row))
                return false;

            return column.TryGetBigInteger(row, out data);
        }

        private bool TryGetRuntimeDecimal(string databoxName, string tableName, string entryIdx, string valueIdx, out decimal data)
        {
            data = 0m;
            if (!TryGetRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.Decimal, out var column, out var row))
                return false;

            return column.TryGetDecimal(row, out data);
        }

        private bool TryGetRuntimeString(string databoxName, string tableName, string entryIdx, string valueIdx, out string data)
        {
            data = null;
            if (!TryGetRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.String, out var column, out var row))
                return false;

            return column.TryGetString(row, out data);
        }

        private bool TryGetRuntimeVector2(string databoxName, string tableName, string entryIdx, string valueIdx, out Vector2 data)
        {
            data = Vector2.zero;
            if (!TryGetRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.Vector2, out var column, out var row))
                return false;

            return column.TryGetVector2(row, out data);
        }

        private bool TryGetRuntimeVector3(string databoxName, string tableName, string entryIdx, string valueIdx, out Vector3 data)
        {
            data = Vector3.zero;
            if (!TryGetRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.Vector3, out var column, out var row))
                return false;

            return column.TryGetVector3(row, out data);
        }

        private bool TryGetRuntimeDictionaryString(string databoxName, string tableName, string entryIdx, string valueIdx, out Dictionary<string, string> data)
        {
            data = null;
            if (!TryGetRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.DictionaryString, out var column, out var row))
                return false;

            return column.TryGetDictionaryString(row, out data);
        }

        private bool TryGetRuntimeStringList(string databoxName, string tableName, string entryIdx, string valueIdx, out IReadOnlyList<string> data)
        {
            data = null;
            if (!TryGetRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.StringList, out var column, out var row))
                return false;

            if (!column.TryGetStringList(row, out var list))
                return false;

            data = list;
            return true;
        }

        private bool TryGetRuntimeIntList(string databoxName, string tableName, string entryIdx, string valueIdx, out IReadOnlyList<int> data)
        {
            data = null;
            if (!TryGetRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.IntList, out var column, out var row))
                return false;

            if (!column.TryGetIntList(row, out var list))
                return false;

            data = list;
            return true;
        }

        private bool TryGetRuntimeStringSearchByAllTable(
            string databoxName,
            string entryIdx,
            string valueIdx,
            out string data)
        {
            data = null;

            var databoxObject = databoxManager.GetDataboxObject(databoxName);
            if (databoxObject?.RuntimeStore == null) return false;

            foreach (var tableId in databoxObject.RuntimeStore.TableIds)
            {
                if (TryGetRuntimeString(databoxName, tableId, entryIdx, valueIdx, out data))
                    return true;
            }

            return false;
        }

        private bool TryGetRuntimeNumber(string databoxName, string tableName, string entryIdx, string valueIdx, out double data)
        {
            data = 0d;

            if (!TryResolveColumn(databoxName, tableName, entryIdx, valueIdx, out var column, out var row)) return false;

            // 숫자 계열은 Int/Float/Double 어느 타입이든 받아 double 로 캐스팅한다
            switch (column.Kind)
            {
                case RuntimeDataboxValueKind.Int:
                {
                    if (!column.TryGetInt(row, out var intData)) return false;
                    data = intData;
                    return true;
                }
                case RuntimeDataboxValueKind.Float:
                {
                    if (!column.TryGetFloat(row, out var floatData)) return false;
                    data = floatData;
                    return true;
                }
                case RuntimeDataboxValueKind.Double:
                    return column.TryGetDouble(row, out data);
                default:
                    WarnKindMismatch(databoxName, tableName, entryIdx, valueIdx, "Int/Float/Double", column.Kind);
                    return false;
            }
        }

        private bool TryGetRuntimeResourcePath(string databoxName, string tableName, string entryIdx, string valueIdx, out string resourcePath)
        {
            resourcePath = null;

            if (!TryResolveColumn(databoxName, tableName, entryIdx, valueIdx, out var column, out var row)) return false;
            if (!column.TryGetResource(row, out var resourceValue)) return false;

            resourcePath = resourceValue.ResourcePath;
            return !string.IsNullOrEmpty(resourcePath);
        }

        private bool TryGetWritableRuntimeColumn(string databoxName, string tableName, string entryIdx, string valueIdx, RuntimeDataboxValueKind kind, out RuntimeDataboxColumn column, out int row)
        {
            column = null;
            row = -1;

            var databoxObject = databoxManager.GetDataboxObject(databoxName);
            if (databoxObject?.RuntimeStore == null) return false;

            var table = databoxObject.RuntimeStore.GetOrCreateTable(tableName);
            row = table.GetOrCreateRow(entryIdx);
            column = table.GetOrCreateColumn(valueIdx, kind);
            return column.Kind == kind;
        }

        private bool TrySetRuntimeBool(string databoxName, string tableName, string entryIdx, string valueIdx, bool data)
        {
            if (!TryGetWritableRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.Bool, out var column, out var row))
                return false;

            column.SetBool(row, data);
            return true;
        }

        private bool TrySetRuntimeInt(string databoxName, string tableName, string entryIdx, string valueIdx, int data)
        {
            if (!TryGetWritableRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.Int, out var column, out var row))
                return false;

            column.SetInt(row, data);
            return true;
        }

        private bool TrySetRuntimeFloat(string databoxName, string tableName, string entryIdx, string valueIdx, float data)
        {
            if (!TryGetWritableRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.Float, out var column, out var row))
                return false;

            column.SetFloat(row, data);
            return true;
        }

        private bool TrySetRuntimeDouble(string databoxName, string tableName, string entryIdx, string valueIdx, double data)
        {
            if (!TryGetWritableRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.Double, out var column, out var row))
                return false;

            column.SetDouble(row, data);
            return true;
        }

        private bool TrySetRuntimeString(string databoxName, string tableName, string entryIdx, string valueIdx, string data)
        {
            if (!TryGetWritableRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.String, out var column, out var row))
                return false;

            column.SetString(row, data);
            return true;
        }

        private bool TrySetRuntimeDictionaryString(string databoxName, string tableName, string entryIdx, string valueIdx, Dictionary<string, string> data)
        {
            if (!TryGetWritableRuntimeColumn(databoxName, tableName, entryIdx, valueIdx, RuntimeDataboxValueKind.DictionaryString, out var column, out var row))
                return false;

            column.SetDictionaryString(row, data);
            return true;
        }

        public string GetConstraintsData(string idx, string defaultValue = "")
        {
            return GetDataString("Constraints", "constraints", idx, "value", defaultValue);
        }

        public string GetDefaultsData(string idx, string defaultValue = "")
        {
            return GetDataString("Default", "default", idx, "Value", defaultValue);
        }

        public string GetLocalizationData(string key, string lang, string defaultValue = "")
        {
            if (TryGetRuntimeStringSearchByAllTable("Localization", key, lang, out var runtimeData))
                return runtimeData ?? defaultValue;

            return defaultValue;
        }

        public bool GetDataBool(string tableName, string sheetName, string idx, string column, bool defaultValue = false)
        {
            return TryGetRuntimeBool(tableName, sheetName, idx, column, out var runtimeData) ? runtimeData : defaultValue;
        }

        public float GetDataFloat(string tableName, string sheetName, string idx, string column, float defaultValue = 0f)
        {
            return TryGetRuntimeFloat(tableName, sheetName, idx, column, out var runtimeData) ? runtimeData : defaultValue;
        }

        public double GetDataDouble(string tableName, string sheetName, string idx, string column, double defaultValue = 0d)
        {
            return TryGetRuntimeDouble(tableName, sheetName, idx, column, out var runtimeData) ? runtimeData : defaultValue;
        }

        public int GetDataInt(string tableName, string sheetName, string idx, string column, int defaultValue = 0)
        {
            return TryGetRuntimeInt(tableName, sheetName, idx, column, out var runtimeData) ? runtimeData : defaultValue;
        }

        public BigInteger GetDataBigInteger(string tableName, string sheetName, string idx, string column, BigInteger defaultValue)
        {
            return TryGetRuntimeBigInteger(tableName, sheetName, idx, column, out var runtimeData) ? runtimeData : defaultValue;
        }

        public decimal GetDataDecimal(string tableName, string sheetName, string idx, string column, decimal defaultValue = 0)
        {
            return TryGetRuntimeDecimal(tableName, sheetName, idx, column, out var runtimeData) ? runtimeData : defaultValue;
        }

        public string GetDataString(string tableName, string sheetName, string idx, string column, string defaultValue = "")
        {
            // 공백 문자열은 시트에서 비워둔 셀로 보고 "값 없음" 취급한다
            if (!TryGetRuntimeString(tableName, sheetName, idx, column, out var runtimeData)) return defaultValue;

            return string.IsNullOrWhiteSpace(runtimeData) ? defaultValue : runtimeData;
        }

        /// <summary>
        /// Int, Float, Double 어느 숫자 타입 컬럼이든 double 로 캐스팅하여 반환
        /// </summary>
        public double GetDataNumber(string tableName, string sheetName, string idx, string column, double defaultValue = 0)
        {
            return TryGetRuntimeNumber(tableName, sheetName, idx, column, out var runtimeData) ? runtimeData : defaultValue;
        }

        public GameObject GetDataGameObject(string tableName, string sheetName, string idx, string column, GameObject defaultValue = null)
        {
            if (!TryGetRuntimeResourcePath(tableName, sheetName, idx, column, out var resourcePath)) return defaultValue;

            return Resources.Load(resourcePath, typeof(GameObject)) as GameObject;
        }

        public Vector2 GetDataVector2(string tableName, string sheetName, string idx, string column, Vector2 defaultValue)
        {
            return TryGetRuntimeVector2(tableName, sheetName, idx, column, out var runtimeData) ? runtimeData : defaultValue;
        }

        public Vector3 GetDataVector3(string tableName, string sheetName, string idx, string column, Vector3 defaultValue = default)
        {
            return TryGetRuntimeVector3(tableName, sheetName, idx, column, out var runtimeData) ? runtimeData : defaultValue;
        }

        public Dictionary<string, string> GetDataDictionaryString(string tableName, string sheetName, string idx, string column, Dictionary<string, string> defaultValue = null)
        {
            return TryGetRuntimeDictionaryString(tableName, sheetName, idx, column, out var runtimeData) ? runtimeData : defaultValue;
        }

        public IReadOnlyList<string> GetDataStringList(string tableName, string sheetName, string idx, string column, IReadOnlyList<string> defaultValue = null)
        {
            if (TryGetRuntimeStringList(tableName, sheetName, idx, column, out var runtimeData))
                return runtimeData ?? defaultValue ?? Array.Empty<string>();

            return defaultValue ?? Array.Empty<string>();
        }

        // customer_type.menuType 등 IntListType(List<int>) 컬럼 판독. 런타임 스토어에 IntList kind 추가됨.
        public IReadOnlyList<int> GetDataIntList(string tableName, string sheetName, string idx, string column, IReadOnlyList<int> defaultValue = null)
        {
            if (TryGetRuntimeIntList(tableName, sheetName, idx, column, out var runtimeData))
                return runtimeData ?? defaultValue ?? Array.Empty<int>();

            return defaultValue ?? Array.Empty<int>();
        }

        public IReadOnlyCollection<string> GetAllIdxes(string tableName, string sheetName)
        {
            var databoxObject = databoxManager.GetDataboxObject(tableName);
            if (databoxObject?.RuntimeStore == null) return Array.Empty<string>();

            return databoxObject.RuntimeStore.GetEntryIds(sheetName);
        }

        public string GetIdxByColumn(string tableName, string sheetName, string columnName, string column)
        {
            foreach (var idx in GetAllIdxes(tableName, sheetName))
            {
                // 타겟한 컬럼 찾기 (단, 컬럼 타입이 StringType이어야 한다)
                var foundColumn = GetDataString(tableName, sheetName, idx, columnName);
                if (foundColumn == column) return idx;
            }

            return "";
        }

        public List<string> GetAllIdxesByColumn(string tableName, string sheetName, string columnName, string column)
        {
            var idxes = new List<string>();

            foreach (var idx in GetAllIdxes(tableName, sheetName))
            {
                // 타겟한 컬럼 찾기 (단, 컬럼 타입이 StringType이어야 한다)
                var foundColumn = GetDataString(tableName, sheetName, idx, columnName);
                if (foundColumn != column) continue;

                //
                idxes.Add(idx);
            }

            return idxes;
        }

        // BuildingType 컬럼은 시트에 enum 이름 문자열(StringType)로 저장되므로 문자열로 읽어 파싱한다
        public BuildingType GetDataBuildingType(string tableName, string sheetName, string idx, string column, BuildingType defaultValue = BuildingType.Residential)
        {
            var raw = GetDataString(tableName, sheetName, idx, column);
            if (string.IsNullOrEmpty(raw)) return defaultValue;

            return Enum.TryParse<BuildingType>(raw, true, out var runtimeData) ? runtimeData : defaultValue;
        }
        
        // NPCDescriptionType 컬럼은 시트에 enum 이름 문자열(StringType)로 저장되므로 문자열로 읽어 파싱한다
        public NPCDescriptionType GetDataNPCDescriptionType(string tableName, string sheetName, string idx, string column, NPCDescriptionType defaultValue = NPCDescriptionType.Kind)
        {
            var raw = GetDataString(tableName, sheetName, idx, column);
            if (string.IsNullOrEmpty(raw)) return defaultValue;

            return Enum.TryParse<NPCDescriptionType>(raw, true, out var runtimeData) ? runtimeData : defaultValue;
        }

        // VisitPurposeType 컬럼은 시트에 enum 이름 문자열(StringType)로 저장되므로 문자열로 읽어 파싱한다
        public VisitPurposeType GetDataVisitPurposeType(string tableName, string sheetName, string idx, string column, VisitPurposeType defaultValue = VisitPurposeType.Tour)
        {
            var raw = GetDataString(tableName, sheetName, idx, column);
            if (string.IsNullOrEmpty(raw)) return defaultValue;

            return Enum.TryParse<VisitPurposeType>(raw, true, out var runtimeData) ? runtimeData : defaultValue;
        }

        // enum 이름 문자열(StringType) 컬럼 공용 파서
        public TEnum GetDataEnum<TEnum>(string tableName, string sheetName, string idx, string column, TEnum defaultValue) where TEnum : struct, Enum
        {
            var raw = GetDataString(tableName, sheetName, idx, column);
            if (string.IsNullOrEmpty(raw)) return defaultValue;

            return Enum.TryParse<TEnum>(raw, true, out var runtimeData) ? runtimeData : defaultValue;
        }

        #endregion


        public bool IdxExists(string tableName, string sheetName, string idx)
        {
            var databoxObject = databoxManager.GetDataboxObject(tableName);
            return databoxObject?.RuntimeStore != null && databoxObject.RuntimeStore.EntryExists(sheetName, idx);
        }
    }
}