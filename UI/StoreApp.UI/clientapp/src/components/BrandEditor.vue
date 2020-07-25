<template>
  <div>
    <ValidationObserver ref="brandObserver" v-slot="{ validate, reset }">
      <form>
        <ValidationProvider
          v-slot="{ errors }"
          name="Name"
          rules="required|max:32"
        >
          <v-text-field
            class="mb-10"
            v-model="brandInfo.name"
            :counter="32"
            :error-messages="errors"
            label="Name"
            required
          ></v-text-field>
        </ValidationProvider>
      </form>
    </ValidationObserver>
    <v-data-table
      height="400px"
      :headers="headers"
      :items="brandInfo.quantityHistory"
      :options.sync="options"
      sort-by="timeReceived"
      class="elevation-1"
    >
      <template v-slot:top>
        <v-toolbar flat>
          <v-spacer></v-spacer>
          <v-dialog v-model="dialog" max-width="350px">
            <template v-slot:activator="{ on, attrs }">
              <v-btn color="primary" dark class="mb-2" v-bind="attrs" v-on="on"
                >Add quantity</v-btn
              >
            </template>
            <v-card>
              <v-card-title>
                <span class="headline">Add new quantity</span>
              </v-card-title>

              <v-card-text>
                <v-container>
                  <ValidationObserver
                    ref="quantityObserver"
                    v-slot="{ validate, reset }"
                  >
                    <v-row>
                      <ValidationProvider
                        v-slot="{ errors }"
                        name="Quantity"
                        rules="required|numeric"
                      >
                        <v-text-field
                          v-model="editedItem.quantity"
                          :error-messages="errors"
                          label="Quantity"
                          required
                          outlined
                          dense
                        ></v-text-field>
                      </ValidationProvider>
                    </v-row>
                    <v-row>
                      <v-menu
                        ref="startMenu"
                        v-model="startMenu"
                        :close-on-content-click="false"
                        :nudge-right="40"
                        :return-value.sync="editedItem.timeReceived"
                        transition="scale-transition"
                        min-width="290px"
                        offset-y
                      >
                        <template v-slot:activator="{ on, attrs }">
                          <ValidationProvider
                            v-slot="{ errors }"
                            name="Received date"
                            rules="required"
                          >
                            <v-text-field
                              v-model="editedItem.timeReceived"
                              :error-messages="errors"
                              required
                              class="mt-3"
                              label="Received date"
                              dense
                              readonly
                              outlined
                              hide-details
                              v-bind="attrs"
                              v-on="on"
                            ></v-text-field>
                          </ValidationProvider>
                        </template>
                        <v-date-picker
                          v-model="editedItem.timeReceived"
                          no-title
                          scrollable
                        >
                          <v-spacer></v-spacer>
                          <v-btn
                            text
                            color="primary"
                            @click="startMenu = false"
                          >
                            Cancel
                          </v-btn>
                          <v-btn
                            text
                            color="primary"
                            @click="
                              $refs.startMenu.save(editedItem.timeReceived)
                            "
                          >
                            OK
                          </v-btn>
                        </v-date-picker>
                      </v-menu>
                    </v-row>
                  </ValidationObserver>
                </v-container>
              </v-card-text>

              <v-card-actions>
                <v-spacer></v-spacer>
                <v-btn color="blue darken-1" text @click="closeDialog"
                  >Cancel</v-btn
                >
                <v-btn color="blue darken-1" text @click="addQuantity"
                  >Add</v-btn
                >
              </v-card-actions>
            </v-card>
          </v-dialog>
        </v-toolbar>
      </template>
      <template v-slot:item.timeReceived="{ item }">
        {{ item.timeReceived | moment("YYYY/MM/DD HH:mm") }}
      </template>
      <template v-slot:item.actions="{ item }">
        <v-icon @click="deleteQuantity(item)">
          mdi-delete
        </v-icon>
      </template>
    </v-data-table>
  </div>
</template>

<script>
import { required, max, numeric } from "vee-validate/dist/rules";
import {
  extend,
  ValidationObserver,
  ValidationProvider,
  setInteractionMode,
} from "vee-validate";

setInteractionMode("eager");

extend("required", {
  ...required,
  message: "{_field_} can not be empty",
});

extend("max", {
  ...max,
  message: "{_field_} may not be greater than {length} characters",
});

extend("numeric", {
  ...numeric,
  message: "{_field_} should be numeric value",
});

export default {
  name: "BrandEditor",
  props: {
    brandInfo: {
      type: Object,
      required: false,
      default: null,
    },
  },
  components: {
    ValidationProvider,
    ValidationObserver,
  },
  data() {
    return {
      startMenu: false,
      dialog: false,
      editedItem: {
        quantity: "",
        timeReceived: "",
      },
      defaultItem: {
        quantity: "",
        timeReceived: "",
      },
      loading: true,
      options: {},
      headers: [
        { text: "Time received", value: "timeReceived" },
        { text: "Quantity", value: "quantity" },
        { text: "Actions", value: "actions", sortable: false },
      ],
    };
  },
  watch: {
    dialog(val) {
      val || this.closeDialog();
    },
  },
  methods: {
    deleteQuantity(item) {
      const index = this.brandInfo.quantityHistory.indexOf(item);
      confirm("Are you sure you want to delete this item?") &&
        this.brandInfo.quantityHistory.splice(index, 1);
    },
    closeDialog() {
      this.dialog = false;
      this.$nextTick(() => {
        this.editedItem = Object.assign({}, this.defaultItem);
        this.$refs.quantityObserver.reset();
      });
    },
    addQuantity() {
      this.$refs.quantityObserver.validate().then((success) => {
        if (!success) {
          return;
        }

        this.brandInfo.quantityHistory.push({
          quantity: parseInt(this.editedItem.quantity),
          timeReceived: this.$moment(this.editedItem.timeReceived),
        });
        this.closeDialog();
      });
    },
    validate() {
      return this.$refs.brandObserver.validate();
    },
  },
};
</script>

<style scoped></style>
