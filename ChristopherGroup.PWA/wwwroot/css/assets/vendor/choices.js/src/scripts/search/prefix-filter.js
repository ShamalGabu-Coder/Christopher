var SearchByPrefixFilter = /** @class */ (function () {
    function SearchByPrefixFilter(config) {
        this._haystack = [];
        this._fields = config.searchFields;
    }
    SearchByPrefixFilter.prototype.index = function (data) {
        this._haystack = data;
    };
    SearchByPrefixFilter.prototype.reset = function () {
        this._haystack = [];
    };
    SearchByPrefixFilter.prototype.isEmptyIndex = function () {
        return !this._haystack.length;
    };
    SearchByPrefixFilter.prototype.search = function (_needle) {
        var fields = this._fields;
        if (!fields || !fields.length || !_needle) {
            return [];
        }
        var needle = _needle.toLowerCase();
        return this._haystack
            .filter(function (obj) { return fields.some(function (field) { return field in obj && obj[field].toLowerCase().startsWith(needle); }); })
            .map(function (value, index) {
            return {
                item: value,
                score: index,
                rank: index + 1,
            };
        });
    };
    return SearchByPrefixFilter;
}());
export { SearchByPrefixFilter };
