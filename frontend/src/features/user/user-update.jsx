import {useForm} from "@tanstack/react-form";
import FormField from "@components/form-field.jsx";
import {getErrorEmail, getErrorEndsWith, getErrorMinLength} from "@utils/validators.js";
import useFetch from "@/hooks/use-fetch.js";
import {URL_USER} from "@utils/urls.js";
import Button from "@components/button.jsx";
import css from "@features/user/user-update.module.css"
import {useEffect, useState} from "react";

const FIELD_NAMES = {
  name: 'name',
  email: 'email',
  username: 'username',
  height: 'height',
  weight: 'weight',
  dateOfBirth: 'dateOfBirth',
}

const INITIAL_STATE_RECIPE = {};

const TODAY = (new Date()).toISOString().slice(0, 10);

const UserUpdate = () => {
  const doFetch = useFetch();

  const [user, setUser] = useState(INITIAL_STATE_RECIPE);
  const [isLoadingUser, setIsLoadingUser] = useState(false);

  const form = useForm({
    defaultValues: {
      [FIELD_NAMES.name]: user.name || '',
      [FIELD_NAMES.email]: user.email || '',
      [FIELD_NAMES.username]: user.username || '',
      [FIELD_NAMES.height]: user.height || 0,
      [FIELD_NAMES.weight]: user.weight || 0,
      [FIELD_NAMES.dateOfBirth]: (user.dateOfBirth || TODAY).slice(0, 10),
    },
    onSubmit: async ({value}) => {
      const response = await doFetch(
        URL_USER,
        {
          method: 'PUT',
          values: value
        },
      )

      if (response.success) {
        setUser((previousState) => ({...previousState, ...value}))
      }
    },
  })

  useEffect(() => {
    let ignore = false;
    const fetchUser = async () => {
      const response = await doFetch(URL_USER);
      if (!ignore && response?.success && response?.data) {
        setUser(response.data)
      }
      setIsLoadingUser(false)
    }
    setIsLoadingUser(true);
    setUser(INITIAL_STATE_RECIPE)
    fetchUser();

    return () => {
      ignore = true;
    }
  }, [doFetch]);

  return (
    <>
      <h1 className={css.title}>{user.name}</h1>
      <form
        onSubmit={(event) => {
          event.preventDefault()
          event.stopPropagation()
          form.handleSubmit()
        }}
      >
        <form.Field
          name={FIELD_NAMES.name}
          validators={{
            onChange: ({value}) => getErrorMinLength(value, 3),
          }}
          children={(field) => (
            <FormField
              label="Name"
              field={field}
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.username}
          validators={{
            onChange: ({value}) => getErrorMinLength(value, 3),
          }}
          children={(field) => (
            <FormField
              label="Username"
              field={field}
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.email}
          validators={{
            onChange: ({value}) => {
              const emailError = getErrorEmail(value);
              if (emailError) {
                return emailError
              }
              const endsWithError = getErrorEndsWith(value, '@algebra.hr')
              if (endsWithError) {
                return endsWithError
              }
            },
          }}
          children={(field) => (
            <FormField
              label="Email"
              field={field}
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.height}
          children={(field) => (
            <FormField
              label="Height"
              type="number"
              step={1}
              min={50}
              max={300}
              field={field}
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.weight}
          children={(field) => (
            <FormField
              label="Weight"
              type="number"
              step={1}
              min={20}
              max={300}
              field={field}
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.dateOfBirth}
          children={(field) => (
            <FormField
              label="Date of Birth"
              type="date"
              min="1901-01-01"
              max={TODAY}
              field={field}
            />
          )}
        />
        <form.Subscribe
          selector={(state) => [state.canSubmit, state.isSubmitting]}
          children={([canSubmit, isSubmitting]) => (
            <Button type="submit" disabled={!canSubmit} loading={isSubmitting || isLoadingUser}
                    color='primary'>
              Save
            </Button>
          )}
        />
      </form>
    </>
  )
}

export default UserUpdate
