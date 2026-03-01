import {configureStore} from '@reduxjs/toolkit'
import auth from '@features/auth/slice'
import {AUTH_SLICE} from "@utils/slices.js";

export default configureStore({
  reducer: {
    [AUTH_SLICE]: auth,
  },
})
