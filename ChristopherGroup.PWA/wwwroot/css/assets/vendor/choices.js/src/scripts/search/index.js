import { SearchByPrefixFilter } from './prefix-filter';
import { SearchByFuse } from './fuse';
import { searchFuse } from '../interfaces/build-flags';
export function getSearcher(config) {
    if (searchFuse) {
        return new SearchByFuse(config);
    }
    return new SearchByPrefixFilter(config);
}
